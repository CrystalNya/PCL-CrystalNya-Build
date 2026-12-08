using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CrystalNyaCore;
using Newtonsoft.Json.Linq;
using PCLCS;

namespace PCL;

internal static class ModPresetUi
{
	internal static void AddProject(ResourceProject project)
	{
		try
		{
			var presets = ModPresetStore.Load();
			var panel = new StackPanel { MinWidth = 380 };
			var search = new MySearchBox { HintText = "搜索预设名称", Margin = new Thickness(0, 0, 0, 8) };
			panel.Children.Add(search);
			var rows = new List<MyListItem>();
			foreach (var preset in presets)
			{
				bool included = preset.Mods.Any(mod => mod.Platform == project.Platform && mod.ProjectId == project.Id);
				var row = new MyListItem
				{
					Title = preset.Name,
					Info = included ? "已加入" : $"{preset.Mods.Count} 个 Mod",
					Height = 42,
					Type = MyListItem.CheckType.Clickable,
					IsScaleAnimationEnabled = false,
					Tag = preset.Name
				};
				rows.Add(row);
				panel.Children.Add(row);
			}
			var create = new MyListItem
			{
				Title = "新建预设",
				Height = 42,
				Type = MyListItem.CheckType.Clickable,
				IsScaleAnimationEnabled = false,
				Tag = "new"
			};
			var noMatches = new TextBlock { Text = "没有匹配的预设", Margin = new Thickness(8, 6, 8, 6), Visibility = Visibility.Collapsed };
			panel.Children.Add(noMatches);
			panel.Children.Add(create);
			search.TextChanged += (_, _) =>
			{
				string query = search.Text?.Trim() ?? "";
				foreach (var row in rows)
				{
					row.Visibility = row.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
						? Visibility.Visible : Visibility.Collapsed;
				}
				noMatches.Visibility = query.Length > 0 && rows.All(row => row.Visibility == Visibility.Collapsed)
					? Visibility.Visible : Visibility.Collapsed;
			};
			int? selection = ModMain.MyMsgBoxSelect(panel, "加入 Mod 预设", "取消");
			if (!selection.HasValue) return;
			string name;
			if (selection.Value == presets.Count)
			{
				name = PromptName(presets, "新建 Mod 预设");
				if (name == null) return;
				if (!ModPresetStore.Create(name))
				{
					ModMain.Hint("已有同名 Mod 预设。", ModMain.HintType.Red);
					return;
				}
			}
			else
			{
				name = presets[selection.Value].Name;
			}
			ModMain.Hint(ModPresetStore.AddMod(name, project)
				? $"已加入 Mod 预设「{name}」"
				: $"此 Mod 已在预设「{name}」中", ModMain.HintType.Green);
		}
		catch (Exception ex)
		{
			ShowError("加入 Mod 预设失败", ex);
		}
	}

	internal static string PromptName(IReadOnlyList<ModPreset> presets, string title, string initialName = null, string excludedName = null)
	{
		return ModMain.MyMsgBoxInput(title, DefaultInput: initialName, ValidateRules: new Collection<ValidateBase>
		{
			new ValidateNullOrWhiteSpace(),
			new ValidateLength(1, 60),
			new ValidateFunc(input => presets.Any(preset =>
				!string.Equals(preset.Name, excludedName, StringComparison.OrdinalIgnoreCase) &&
				string.Equals(preset.Name, input?.Trim(), StringComparison.OrdinalIgnoreCase))
				? "已有同名预设。" : "")
		}, HintText: "输入预设名称")?.Trim();
	}

	internal static async Task InstallAsync(ModPreset preset)
	{
		string folder = ModMinecraft.McFolderSelected;
		var instances = await Task.Run(() => FindInstances(folder));
		if (instances.Count == 0)
		{
			ModMain.MyMsgBox("当前 Minecraft 文件夹中没有可用的 Mod 游戏版本。请先安装带 Mod 加载器的版本，或在启动页切换 Minecraft 文件夹。", "安装 Mod 预设");
			return;
		}

		var options = instances.Select(instance => (IMyRadio)new MyRadioBox
		{
			Text = $"{instance.Instance.Name}（{instance.Instance.Version.VanillaName} / {(instance.IsQuilt ? "Quilt" : instance.Instance.Version.ModLoaders.ToString())}）"
		}).ToList();
		int? index = ModMain.MyMsgBoxSelect(options, $"选择「{preset.Name}」的安装版本", "安装", "取消");
		if (!index.HasValue)
		{
			return;
		}
		if (!string.Equals(folder, ModMinecraft.McFolderSelected, StringComparison.OrdinalIgnoreCase))
		{
			ModMain.Hint("Minecraft 文件夹已切换，请重新选择安装版本。", ModMain.HintType.Red);
			return;
		}

		var (instance, isQuilt) = instances[index.Value];
		if (!DirectoryUtils.Exists(instance.PathVersion))
		{
			ModMain.Hint("找不到目标版本，请重新选择安装版本。", ModMain.HintType.Red);
			return;
		}
		string gameDirectory = instance.PathIndie;
		string modsDirectory = Path.Combine(gameDirectory, "mods");
		bool shared = string.Equals(gameDirectory, folder, StringComparison.OrdinalIgnoreCase);
		if (shared && ModMain.MyMsgBox($"「{instance.Name}」使用共享 Mods 文件夹，此次安装也会影响使用该文件夹的其他版本。\n\n{modsDirectory}",
			"安装到共享目录", "继续安装", "取消", IsWarn: true) != 1)
		{
			return;
		}

		await ModPresetInstaller.InstallAsync(preset, new ModPresetInstaller.Target(
			instance.Name, instance.Version.VanillaName, instance.Version.ModLoaders, modsDirectory, isQuilt));
	}

	internal static List<(ModMinecraft.McInstance Instance, bool IsQuilt)> FindInstances(string folder)
	{
		var instances = new List<(ModMinecraft.McInstance Instance, bool IsQuilt)>();
		if (string.IsNullOrEmpty(folder))
		{
			return instances;
		}
		var versions = DirectoryUtils.GetInfo(Path.Combine(folder, "versions"));
		if (!versions.Exists)
		{
			return instances;
		}

		foreach (var directory in versions.EnumerateDirectories())
		{
			if (FileUtils.Exists(Path.Combine(directory.FullName, ".pclignore")) ||
				!directory.EnumerateFiles("*.json").Any())
			{
				continue;
			}

			string path = PathUtils.RemoveExtendedPrefix(directory.FullName);
			var instance = new ModMinecraft.McInstance(path.Contains(":") ? path : directory.Name).Load();
			if (instance.State != ModMinecraft.McInstanceState.Error &&
				instance.Version.ModLoaders != ModLoaders.None &&
				instance.Version.Reliable &&
				!string.IsNullOrEmpty(instance.Version.VanillaName) &&
				instance.Version.VanillaName != "Unknown" && instance.Version.VanillaName != "pending")
			{
				bool isQuilt = instance.JsonObject["libraries"]?.OfType<JObject>().Any(library =>
					library.Value<string>("name")?.StartsWith("org.quiltmc:quilt-loader:", StringComparison.OrdinalIgnoreCase) == true) == true;
				instances.Add((instance, isQuilt));
			}
		}

		return instances.OrderBy(instance => instance.Instance.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	internal static void ShowError(string message, Exception exception)
	{
		Logger.Error(exception, message, (LogBehavior)1);
		ModMain.MyMsgBox(exception.Message, message, IsWarn: true);
	}
}
