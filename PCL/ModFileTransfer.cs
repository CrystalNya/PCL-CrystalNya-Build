using System;
using System.IO;
using System.Linq;
using CrystalNyaCore;

namespace PCL;

internal static class ModFileTransfer
{
	internal static bool CanDownload(ResourceVersion version) =>
		version?.DownloadAvailable == true && ModPresetResolver.IsModFileName(version.FileName)
		&& version.DownloadUrls.Any(url => !string.IsNullOrWhiteSpace(url));

	internal static string InstallName(string path)
	{
		string name = Path.GetFileName(path);
		// 直接拖入的 zip 交给整合包安装器处理。
		if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) return null;
		string enabled = LocalResourceFile.GetEnabledName(name);
		if (string.IsNullOrWhiteSpace(enabled)) return null;
		if (enabled != name && !enabled.Contains(".")) enabled += ".jar";
		return ModPresetResolver.IsModFileName(enabled) ? enabled : null;
	}

	internal static string UpdateName(LocalResourceFile item, string newName)
	{
		if (!ModPresetResolver.IsModFileName(newName)) throw new InvalidDataException("无效的 Mod 更新文件名。");
		string current = item.EnabledName;
		string published = item.ProjectVersion?.FileName;
		// 只替换完整的旧文件名，避免改坏自定义文件名、游戏版本号和禁用后缀。
		int start = string.IsNullOrEmpty(published) ? -1 : current.Length - published.Length;
		if (start < 0 || !current.EndsWith(published, StringComparison.OrdinalIgnoreCase)) return item.File.Name;
		return current.Substring(0, start) + newName + item.File.Name.Substring(current.Length);
	}

	internal static void CheckUpdate(string original, string destination)
	{
		if (!FileUtils.Exists(original)) throw new FileNotFoundException("找不到原有的 Mod 文件。", original);
		if (!SamePath(original, destination) && FileUtils.Exists(destination))
			throw new IOException($"已存在同名文件，未覆盖：{Path.GetFileName(destination)}");
	}

	private static bool SamePath(string a, string b) =>
		string.Equals(PathUtils.ForCompare(a), PathUtils.ForCompare(b), StringComparison.OrdinalIgnoreCase);

	// 安装时 original 为空。更新时保留原文件，直到写入同一卷的临时文件成功。
	internal static void CopyIntoPlace(string source, string destination, string original = null)
	{
		if (!FileUtils.Exists(source)) throw new FileNotFoundException("找不到待安装的 Mod 文件。", source);
		if (SamePath(source, destination)) return;
		if (original != null) CheckUpdate(original, destination);
		string folder = Path.GetDirectoryName(destination);
		if (original == null) DirectoryUtils.Create(folder);
		string staged = PathUtils.ForApi(Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp"));
		string target = PathUtils.ForApi(destination);
		try
		{
			File.Copy(PathUtils.ForApi(source), staged);
			if (original != null && !SamePath(original, destination))
			{
				// File.Move 不覆盖并发创建的同名文件。
				File.Move(staged, target);
				try
				{
					FileUtils.Delete(original, true);
				}
				catch
				{
					if (FileUtils.Exists(original)) File.Delete(target);
					throw;
				}
			}
			else if (original == null && !File.Exists(target))
			{
				File.Move(staged, target);
			}
			else
			{
				string backup = destination + "." + Guid.NewGuid().ToString("N") + ".bak";
				File.Replace(staged, target, PathUtils.ForApi(backup));
				try
				{
					FileUtils.Delete(backup, true);
				}
				catch (Exception ex)
				{
					Logger.Warn(ex, $"旧版 Mod 已保留在 {backup}", (LogBehavior)1, "ModFileTransfer.cs");
				}
			}
		}
		finally
		{
			if (File.Exists(staged)) FileUtils.Delete(staged, false);
		}
	}
}
