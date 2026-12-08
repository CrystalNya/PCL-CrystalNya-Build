using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CrystalNyaCore;
using Newtonsoft.Json;
using PCLCS;

namespace PCL;

[JsonObject(MemberSerialization.OptIn)]
internal sealed class ModPresetEntry
{
	[JsonProperty(Required = Required.Always)]
	internal ResourcePlatforms Platform { get; }

	[JsonProperty(Required = Required.Always)]
	internal string ProjectId { get; }

	[JsonProperty(Required = Required.Always)]
	internal string Name { get; }

	[JsonConstructor]
	internal ModPresetEntry(ResourcePlatforms platform, string projectId, string name)
	{
		if (platform != ResourcePlatforms.Modrinth && platform != ResourcePlatforms.CurseForge)
		{
			throw new ArgumentException("预设只支持 Modrinth 和 CurseForge 的 Mod。", nameof(platform));
		}
		if (string.IsNullOrWhiteSpace(projectId))
		{
			throw new ArgumentException("Mod 工程 ID 不能为空。", nameof(projectId));
		}

		Platform = platform;
		ProjectId = projectId;
		Name = string.IsNullOrWhiteSpace(name) ? projectId : name;
	}

	internal bool Matches(ModPresetEntry other)
	{
		return Platform == other.Platform && string.Equals(ProjectId, other.ProjectId, StringComparison.Ordinal);
	}
}

[JsonObject(MemberSerialization.OptIn)]
internal sealed class ModPreset
{
	[JsonProperty(Required = Required.Always)]
	internal string Name { get; }

	[JsonProperty(Required = Required.Always)]
	internal IReadOnlyList<ModPresetEntry> Mods { get; }

	[JsonConstructor]
	internal ModPreset(string name, IReadOnlyList<ModPresetEntry> mods)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("预设名称不能为空。", nameof(name));
		}
		if (mods == null || mods.Any(mod => mod == null))
		{
			throw new ArgumentException("预设的 Mod 列表无效。", nameof(mods));
		}

		Name = name.Trim();
		Mods = Array.AsReadOnly(mods.ToArray());
	}
}

internal static class ModPresetStore
{
	private static readonly object SyncRoot = new object();
	private static string FilePath => Path.Combine(Paths.BaseThenName, "ModPresets.json");

	internal static IReadOnlyList<ModPreset> Load()
	{
		lock (SyncRoot)
		{
			return Read().AsReadOnly();
		}
	}

	internal static bool Create(string presetName)
	{
		var preset = new ModPreset(presetName, Array.Empty<ModPresetEntry>());
		lock (SyncRoot)
		{
			List<ModPreset> presets = Read();
			if (Find(presets, preset.Name) >= 0)
			{
				return false;
			}

			presets.Add(preset);
			Write(presets);
			return true;
		}
	}

	internal static bool Rename(string presetName, string newName)
	{
		lock (SyncRoot)
		{
			List<ModPreset> presets = Read();
			int index = Find(presets, presetName);
			if (index < 0)
			{
				return false;
			}

			ModPreset current = presets[index];
			var renamed = new ModPreset(newName, current.Mods);
			int targetIndex = Find(presets, renamed.Name);
			if (targetIndex >= 0 && (targetIndex != index || string.Equals(current.Name, renamed.Name, StringComparison.Ordinal)))
			{
				return false;
			}

			presets[index] = renamed;
			Write(presets);
			return true;
		}
	}

	internal static bool Duplicate(string presetName, string newName)
	{
		lock (SyncRoot)
		{
			List<ModPreset> presets = Read();
			int index = Find(presets, presetName);
			if (index < 0)
			{
				return false;
			}

			var duplicate = new ModPreset(newName, presets[index].Mods);
			if (Find(presets, duplicate.Name) >= 0)
			{
				return false;
			}

			presets.Add(duplicate);
			Write(presets);
			return true;
		}
	}


	internal static bool Delete(string presetName)
	{
		lock (SyncRoot)
		{
			List<ModPreset> presets = Read();
			int index = Find(presets, presetName);
			if (index < 0)
			{
				return false;
			}

			presets.RemoveAt(index);
			Write(presets);
			return true;
		}
	}

	internal static int AddMods(string presetName, IReadOnlyCollection<ModPresetEntry> entries, bool createPreset)
	{
		if (entries == null)
		{
			throw new ArgumentNullException(nameof(entries));
		}
		if (entries.Count == 0)
		{
			return 0;
		}

		lock (SyncRoot)
		{
			List<ModPreset> presets = Read();
			int index = Find(presets, presetName);
			if (createPreset ? index >= 0 : index < 0)
			{
				throw new InvalidOperationException(createPreset ? "已有同名 Mod 预设。" : "找不到指定的 Mod 预设。");
			}

			var mods = createPreset ? new List<ModPresetEntry>() : new List<ModPresetEntry>(presets[index].Mods);
			var identities = new HashSet<(ResourcePlatforms, string)>(mods.Select(mod => (mod.Platform, mod.ProjectId)));
			int added = 0;
			foreach (ModPresetEntry entry in entries)
			{
				if (identities.Add((entry.Platform, entry.ProjectId)))
				{
					mods.Add(entry);
					added++;
				}
			}
			if (added == 0)
			{
				return 0;
			}

			var updated = new ModPreset(createPreset ? presetName : presets[index].Name, mods);
			if (createPreset)
				presets.Add(updated);
			else
				presets[index] = updated;

			Write(presets);
			return added;
		}
	}

	internal static bool RemoveMod(string presetName, ModPresetEntry entry)
	{
		if (entry == null)
		{
			throw new ArgumentNullException(nameof(entry));
		}
		return RemoveMods(presetName, new[] { entry });
	}

	internal static bool RemoveMods(string presetName, IReadOnlyCollection<ModPresetEntry> entries)
	{
		if (entries == null)
		{
			throw new ArgumentNullException(nameof(entries));
		}
		var identities = new HashSet<(ResourcePlatforms Platform, string ProjectId)>();
		foreach (ModPresetEntry entry in entries)
		{
			if (entry == null)
			{
				throw new ArgumentException("要移除的 Mod 列表无效。", nameof(entries));
			}
			identities.Add((entry.Platform, entry.ProjectId));
		}
		if (identities.Count == 0)
		{
			return false;
		}

		lock (SyncRoot)
		{
			List<ModPreset> presets = Read();
			int index = Find(presets, presetName);
			if (index < 0)
			{
				return false;
			}

			ModPreset preset = presets[index];
			List<ModPresetEntry> mods = preset.Mods.Where(mod => !identities.Contains((mod.Platform, mod.ProjectId))).ToList();
			if (mods.Count == preset.Mods.Count)
			{
				return false;
			}

			presets[index] = new ModPreset(preset.Name, mods);
			Write(presets);
			return true;
		}
	}


	private static int Find(List<ModPreset> presets, string name)
	{
		return presets.FindIndex(preset => string.Equals(preset.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase));
	}

	private static List<ModPreset> Read()
	{
		string json;
		try
		{
			json = File.ReadAllText(FilePath, Encoding.UTF8);
		}
		catch (FileNotFoundException)
		{
			return new List<ModPreset>();
		}
		catch (DirectoryNotFoundException)
		{
			return new List<ModPreset>();
		}

		List<ModPreset> presets = JsonConvert.DeserializeObject<List<ModPreset>>(json);
		if (presets == null || presets.Any(preset => preset == null) ||
			presets.Select(preset => preset.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != presets.Count)
		{
			throw new InvalidDataException("Mod 预设文件的格式无效。");
		}
		return presets;
	}

	private static void Write(List<ModPreset> presets)
	{
		string path = FilePath;
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			byte[] contents = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(presets, Formatting.Indented));
			using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				stream.Write(contents, 0, contents.Length);
				stream.Flush(flushToDisk: true);
			}

			if (File.Exists(path))
			{
				File.Replace(temporary, path, null);
			}
			else
			{
				File.Move(temporary, path);
			}
		}
		finally
		{
			try
			{
				File.Delete(temporary);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}
}
