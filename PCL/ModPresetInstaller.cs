using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PCLCS;

namespace PCL;

internal static class ModPresetInstaller
{
	internal sealed class Target
	{
		internal string Name { get; }
		internal string GameVersion { get; }
		internal ModLoaders Loaders { get; }
		internal string ModsDirectory { get; }
		internal bool IsQuilt { get; }

		internal Target(string name, string gameVersion, ModLoaders loaders, string modsDirectory, bool isQuilt = false)
		{
			Name = name;
			GameVersion = gameVersion;
			Loaders = loaders;
			ModsDirectory = Path.GetFullPath(modsDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			IsQuilt = isQuilt;
		}
	}

	private sealed class InstallResult
	{
		internal int Installed;
		internal readonly List<string> Existing = new();
		internal readonly List<string> Unavailable = new();
		internal readonly List<string> Failed = new();
	}

	// InstallAsync is called on the UI dispatcher. Shared instance directories use the same entry.
	private static readonly HashSet<string> ActiveTargets = new(StringComparer.OrdinalIgnoreCase);

	internal static async Task InstallAsync(ModPreset preset, Target target)
	{
		if (!ActiveTargets.Add(target.ModsDirectory))
		{
			ModMain.Hint("该 Mod 文件夹已有预设安装任务。");
			return;
		}

		string name = $"安装 Mod 预设 {preset.Name} → {target.Name}";
		try
		{
			var completion = new TaskCompletionSource<ModBase.LoadState>(TaskCreationOptions.RunContinuationsAsynchronously);
			var install = new ModLoader.LoaderTask<int, InstallResult>("查找并安装 Mod", task => Install(preset, target, task));
			var loader = new ModLoader.LoaderCombo<int>(name, new ModLoader.LoaderBase[] { install });
			loader.OnStateChangedUi += (_, state, _) =>
			{
				if (state is ModBase.LoadState.Finished or ModBase.LoadState.Failed or ModBase.LoadState.Canceled)
				{
					completion.TrySetResult(state);
				}
			};
			loader.Start(1);
			ModLoader.LoaderTaskbarAdd(loader);
			ModMain.FrmMain.BtnExtraDownload.ShowRefresh();
			ModMain.FrmMain.BtnExtraDownload.Ribble();

			ModBase.LoadState finalState = await completion.Task;
			if (finalState == ModBase.LoadState.Finished)
			{
				ShowResult(name, install.Output);
			}
			else
			{
				ModDownloadLib.LoaderStateChangedHintOnly(loader);
			}
		}
		finally
		{
			ActiveTargets.Remove(target.ModsDirectory);
		}
	}

	private static void Install(ModPreset preset, Target target, ModLoader.LoaderTask<int, InstallResult> task)
	{
		var result = new InstallResult();
		IReadOnlyList<ModPresetEntry> mods = preset.Mods;
		ThrowIfCanceled(task);
		var existingProjects = FindExistingProjects(mods, target, task);
		for (int i = 0; i < mods.Count; i++)
		{
			if (IsCanceled(task))
			{
				return;
			}

			ModPresetEntry entry = mods[i];
			try
			{
				if (existingProjects.TryGetValue((entry.Platform, entry.ProjectId), out string existing))
				{
					AddResult(result.Existing, entry, $"已存在 {existing}");
					continue;
				}

				ResourceVersion version = ModPresetResolver.Resolve(entry, target.GameVersion, target.Loaders, target.IsQuilt);
				if (version == null)
				{
					AddResult(result.Unavailable, entry, "找不到适配的 Release");
					continue;
				}
				if (!IsModFileName(version.FileName))
				{
					throw new InvalidDataException("平台返回的 Mod 文件名无效。");
				}

				string destination = Path.Combine(target.ModsDirectory, version.FileName);
				if (CheckExistingFile(destination) is string existingFile)
				{
					AddResult(result.Existing, entry, $"已存在 {existingFile}");
					continue;
				}

				if (DownloadAndInstall(entry, target, version, destination, task, i, mods.Count) is string concurrentFile)
				{
					AddResult(result.Existing, entry, $"已存在 {concurrentFile}");
					continue;
				}
				result.Installed++;
			}
			catch (Exception ex) when (ex is not ThreadInterruptedException && !IsCanceled(task))
			{
				result.Failed.Add($"{entry.Name}（{ExceptionExtensions.GetDisplay(ex, false)}）");
				Logger.Warn(ex, $"预设 {preset.Name} 安装 {entry.Name} 到 {target.Name} 失败", LogBehavior.None);
			}
			finally
			{
				task.Progress = (i + 1d) / mods.Count;
			}
		}
		task.Output = result;
	}

	private static string DownloadAndInstall(ModPresetEntry entry, Target target, ResourceVersion version,
		string destination, ModLoader.LoaderTask<int, InstallResult> task, int index, int count)
	{
		ThrowIfCanceled(task);
		// A unique sibling directory keeps incomplete files out of the game's Mod folder.
		string stagingDirectory = Path.Combine(Path.GetDirectoryName(target.ModsDirectory), ".pcl-mod-preset-" + Guid.NewGuid().ToString("N"));
		string stagingFile = Path.Combine(stagingDirectory, "download.tmp");
		var download = new ModNet.LoaderDownload($"下载 {entry.Name}", new[]
		{
			version.ToNetFile(stagingFile, ResourceVersion.DownloadReason.Standalone, target.GameVersion,
				target.IsQuilt ? ModLoaders.None : target.Loaders)
		});
		try
		{
			download.Start();
			while (download.State == ModBase.LoadState.Loading)
			{
				ThrowIfCanceled(task);
				task.Progress = (index + download.Progress) / count;
				Thread.Sleep(25);
			}
			ThrowIfCanceled(task);
			if (download.State != ModBase.LoadState.Finished)
			{
				throw new IOException("Mod 文件下载失败。", download.Error);
			}

			Directory.CreateDirectory(target.ModsDirectory);
			if (CheckExistingFile(destination) is string existingFile)
			{
				return existingFile;
			}

			ThrowIfCanceled(task);
			try
			{
				File.Move(stagingFile, destination);
			}
			catch (IOException) when (File.Exists(destination))
			{
				return Path.GetFileName(destination);
			}
			return null;
		}
		finally
		{
			if (download.State == ModBase.LoadState.Loading)
			{
				// The legacy downloader can still write during initialization or merge.
				// After cancellation its current file can finish in staging and is never committed.
				_ = ClearAfterDownloadAsync(download, stagingDirectory, stagingFile);
			}
			else
			{
				ClearStagingDirectory(stagingDirectory, stagingFile);
			}
		}
	}

	private static async Task ClearAfterDownloadAsync(ModNet.LoaderDownload download, string directory, string file)
	{
		while (download.State == ModBase.LoadState.Loading)
		{
			await Task.Delay(100).ConfigureAwait(false);
		}
		ClearStagingDirectory(directory, file);
	}

	private static void ClearStagingDirectory(string directory, string file)
	{
		try
		{
			if (Directory.Exists(directory))
			{
				File.Delete(file);
				Directory.Delete(directory);
			}
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			Logger.Warn(ex, $"Mod preset staging cleanup: {directory}", LogBehavior.None);
		}
	}

	private static bool IsCanceled(ModLoader.LoaderTask<int, InstallResult> task)
	{
		return task.IsCanceled || task.Parent.State == ModBase.LoadState.Canceled;
	}

	private static void ThrowIfCanceled(ModLoader.LoaderTask<int, InstallResult> task)
	{
		if (IsCanceled(task))
		{
			throw new OperationCanceledException();
		}
	}

	private static bool IsModFileName(string name)
	{
		if (string.IsNullOrEmpty(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || Path.GetFileName(name) != name)
		{
			return false;
		}
		return Path.GetExtension(name).ToLowerInvariant() is ".jar" or ".zip" or ".litemod";
	}

	private static string CheckExistingFile(string destination)
	{
		foreach (string suffix in new[] { "", ".disabled", ".old" })
		{
			if (File.Exists(destination + suffix))
			{
				return Path.GetFileName(destination + suffix);
			}
		}
		return null;
	}

	private static Dictionary<(ResourcePlatforms Platform, string Id), string> FindExistingProjects(
		IReadOnlyList<ModPresetEntry> mods, Target target, ModLoader.LoaderTask<int, InstallResult> task)
	{
		var existing = new Dictionary<(ResourcePlatforms, string), string>();
		try
		{
			if (!Directory.Exists(target.ModsDirectory))
			{
				return existing;
			}

			string cache = FileUtils.TryReadAsString(Path.Combine(ModBase.PathTemp, "Cache", "LocalMod.json"));
			if (string.IsNullOrWhiteSpace(cache))
			{
				return existing;
			}

			// Reuse PCL's package hash and local online-project cache when the project is already known.
			JObject parsed = JObject.Parse(cache);
			if (parsed.Value<int?>("version") != Versions.LocalModCacheVersion)
			{
				return existing;
			}

			var requested = new HashSet<(ResourcePlatforms, string)>(mods.Select(mod => (mod.Platform, mod.ProjectId)));
			var cachedByHash = parsed.Properties()
				.Where(property => property.Name.Length > 40 && property.Value is JObject item && item["Project"] is JObject)
				.Select(property => (Hash: property.Name.Substring(0, 40), Project: (JObject)property.Value["Project"]))
				.Select(item => (item.Hash, Key: ((ResourcePlatforms)item.Project.Value<int>("Platform"), item.Project.Value<string>("Id"))))
				.Where(item => requested.Contains(item.Key))
				.ToLookup(item => item.Hash, item => item.Key, StringComparer.OrdinalIgnoreCase);
			if (cachedByHash.Count == 0)
			{
				return existing;
			}

			foreach (string path in Directory.EnumerateFiles(target.ModsDirectory))
			{
				ThrowIfCanceled(task);
				var file = new LocalResourceFile(path);
				if (!IsModFileName(file.EnabledName))
				{
					continue;
				}
				foreach (var key in cachedByHash[file.ModrinthHash])
				{
					existing[key] = file.File.Name;
				}
			}
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or ArgumentException)
		{
			Logger.Warn(ex, "无法读取已有 Mod 的项目缓存，将继续检查文件名。", LogBehavior.None);
		}
		return existing;
	}

	private static void AddResult(List<string> list, ModPresetEntry entry, string reason)
	{
		list.Add($"{entry.Name}（{reason}）");
		Logger.Info($"Mod 预设跳过 {entry.Name}：{reason}", LogBehavior.None);
	}

	private static void ShowResult(string title, InstallResult result)
	{
		if (result.Existing.Count + result.Unavailable.Count + result.Failed.Count == 0)
		{
			ModMain.Hint($"{title}完成，共安装 {result.Installed} 个 Mod。", ModMain.HintType.Green);
			return;
		}

		var lines = new List<string> { $"已安装 {result.Installed} 个 Mod。" };
		AddDetails(lines, "已存在并保留", result.Existing);
		AddDetails(lines, "缺少适配的 Release", result.Unavailable);
		AddDetails(lines, "安装失败", result.Failed);
		ModMain.MyMsgBox(string.Join(Environment.NewLine, lines), title, IsWarn: result.Failed.Count > 0);
	}

	private static void AddDetails(List<string> lines, string category, List<string> entries)
	{
		if (entries.Count == 0)
		{
			return;
		}

		const int maximumShown = 5;
		lines.Add(string.Empty);
		lines.Add($"{category}（{entries.Count} 项）");
		lines.AddRange(entries.Take(maximumShown));
		if (entries.Count > maximumShown)
		{
			lines.Add("其余项目见启动器日志。");
		}
	}
}
