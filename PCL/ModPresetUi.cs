using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CrystalNyaCore;
using Newtonsoft.Json.Linq;
using PCLCS;

namespace PCL;

internal static class ModPresetUi
{
	internal static void AddProject(ResourceProject project) => AddProjects(new[] { project });

	internal static bool CanAddProject(ResourceProject project) =>
		project is not null && (project.Types & ResourceTypes.Mod) != 0 &&
		(project.Platform is ResourcePlatforms.CurseForge or ResourcePlatforms.Modrinth) &&
		!string.IsNullOrWhiteSpace(project.Id);

	internal static void AddProjects(IReadOnlyList<ResourceProject> projects)
	{
		try
		{
			var recognized = projects.Where(CanAddProject).ToArray();
			int unknown = projects.Count - recognized.Length;
			if (recognized.Length == 0)
			{
				ModMain.Hint("所选 Mod 没有可识别的 Modrinth 或 CurseForge 来源。", ModMain.HintType.Red);
				return;
			}
			var entries = recognized.GroupBy(project => (project.Platform, project.Id))
				.Select(group => new ModPresetEntry(group.Key.Platform, group.Key.Id, group.First().RawName))
				.ToArray();

			var presets = ModPresetStore.Load();
			string Describe(ModPreset preset)
			{
				int included = entries.Count(entry => preset.Mods.Any(mod => mod.Matches(entry)));
				return included == 0 ? $"{preset.Mods.Count} 个 Mod" :
					included == entries.Length ? "已加入" : $"已包含所选的 {included} 个 Mod";
			}

			string summary = projects.Count <= 1 ? null :
				$"已识别 {entries.Length} 个 Mod" + (unknown == 0 ? "" : $"，将跳过 {unknown} 个未识别来源的文件");
			int? selection = SelectPreset(presets, "加入 Mod 预设", Describe, summary, "新建预设");
			if (!selection.HasValue) return;
			bool createPreset = selection.Value == presets.Count;
			string name = createPreset ? PromptName(presets, "新建 Mod 预设") : presets[selection.Value].Name;
			if (name == null) return;

			int added = ModPresetStore.AddMods(name, entries, createPreset);
			var summaries = new List<string> { $"已向预设「{name}」加入 {added} 个 Mod" };
			int duplicates = recognized.Length - added;
			if (duplicates > 0)
			{
				summaries.Add($"{duplicates} 个重复或已加入");
			}
			if (unknown > 0)
			{
				summaries.Add($"{unknown} 个未识别来源");
			}
			ModMain.Hint(string.Join("，", summaries) + "。", added > 0 ? ModMain.HintType.Green : ModMain.HintType.Blue);
		}
		catch (Exception ex)
		{
			ShowError("加入 Mod 预设失败", ex);
		}
	}

	private static int? SelectPreset(IReadOnlyList<ModPreset> presets, string title, Func<ModPreset, string> describe,
		string summary = null, string extraAction = null)
	{
		var panel = new StackPanel { MinWidth = 380 };
		if (summary != null)
		{
			panel.Children.Add(new TextBlock
			{
				Text = summary,
				Margin = new Thickness(4, 0, 4, 8),
				TextWrapping = TextWrapping.Wrap
			});
		}
		var search = new MySearchBox { HintText = "搜索预设名称", Margin = new Thickness(0, 0, 0, 8) };
		search.TextBox.MaxLength = 60;
		panel.Children.Add(search);
		var rows = new List<MyListItem>();
		foreach (var preset in presets)
		{
			var row = new MyListItem
			{
				Title = preset.Name,
				Info = describe(preset),
				Focusable = true,
				Height = 42,
				Type = MyListItem.CheckType.Clickable,
				IsScaleAnimationEnabled = false,
				Tag = preset.Name
			};
			rows.Add(row);
			panel.Children.Add(row);
		}
		var noMatches = new TextBlock { Text = "没有匹配的预设", Margin = new Thickness(8, 6, 8, 6), Visibility = Visibility.Collapsed };
		panel.Children.Add(noMatches);
		if (extraAction != null)
		{
			panel.Children.Add(new MyListItem
			{
				Title = extraAction,
				Focusable = true,
				Height = 42,
				Type = MyListItem.CheckType.Clickable,
				IsScaleAnimationEnabled = false,
				Tag = extraAction
			});
		}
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
		// 搜索框按回车时先定位首个结果，避免触发弹窗默认的“取消”按钮。
		search.PreviewKeyDown += (_, e) =>
		{
			if (e.Key is not (Key.Down or Key.Return)) return;
			e.Handled = true;
			if (!e.IsRepeat) rows.FirstOrDefault(row => row.Visibility == Visibility.Visible)?.Focus();
		};
		return ModMain.MyMsgBoxSelect(panel, title, "取消");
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
		int? index = ModMain.MyMsgBoxSelect(options, $"选择「{preset.Name}」的安装版本（{preset.Mods.Count} 个 Mod）", "安装", "取消");
		if (!index.HasValue)
		{
			return;
		}
		var (instance, isQuilt) = instances[index.Value];
		await InstallToInstanceAsync(preset, instance, isQuilt, folder);
	}

	internal static async Task InstallForCurrentInstanceAsync(ModMinecraft.McInstance instance)
	{
		string folder = ModMinecraft.McFolderSelected;
		if (instance == null || !CanInstall(instance))
		{
			ModMain.Hint("无法确定当前版本的游戏版本号或 Mod 加载器。", ModMain.HintType.Red);
			return;
		}

		var choices = ModPresetStore.Load().Where(preset => preset.Mods.Count > 0).ToArray();
		bool canManage = PageSetupUI.HiddenForceShow || !Settings.Get<bool>("UiHiddenPageSetup");
		if (choices.Length == 0)
		{
			if (!canManage)
			{
				ModMain.Hint("暂无可安装的 Mod 预设。");
				return;
			}
			if (ModMain.MyMsgBox("暂无可安装的预设。可以从 Mod 管理中选中本地 Mod，或在下载详情页加入预设。",
				"从预设安装", "管理预设", "取消") == 1)
				ModMain.FrmMain.PageChange(FormMain.PageType.Setup, FormMain.PageSubType.SetupModPresets);
			return;
		}

		int? index = SelectPreset(choices, $"选择要安装到「{instance.Name}」的预设",
			preset => $"{preset.Mods.Count} 个 Mod", extraAction: canManage ? "管理预设" : null);
		if (!index.HasValue) return;
		if (index.Value == choices.Length)
		{
			ModMain.FrmMain.PageChange(FormMain.PageType.Setup, FormMain.PageSubType.SetupModPresets);
			return;
		}
		if (!ReferenceEquals(instance, PageInstanceLeft.Instance)) return;
		await InstallToInstanceAsync(choices[index.Value], instance, IsQuilt(instance), folder);
	}

	private static async Task InstallToInstanceAsync(ModPreset preset, ModMinecraft.McInstance instance, bool isQuilt, string folder)
	{
		if (!string.Equals(folder, ModMinecraft.McFolderSelected, StringComparison.OrdinalIgnoreCase))
		{
			ModMain.Hint("Minecraft 文件夹已切换，请重新选择安装版本。", ModMain.HintType.Red);
			return;
		}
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
		if (ModMain.FrmMain.PageRight is PageInstanceMod page &&
			string.Equals(PageInstanceLeft.Instance?.PathIndie, gameDirectory, StringComparison.OrdinalIgnoreCase))
		{
			page.ReloadModList();
		}
	}

	private static bool CanInstall(ModMinecraft.McInstance instance) =>
		instance.State != ModMinecraft.McInstanceState.Error &&
		instance.Version.ModLoaders != ModLoaders.None && instance.Version.Reliable &&
		!string.IsNullOrEmpty(instance.Version.VanillaName) &&
		instance.Version.VanillaName != "Unknown" && instance.Version.VanillaName != "pending";

	private static bool IsQuilt(ModMinecraft.McInstance instance) =>
		instance.JsonObject["libraries"]?.OfType<JObject>().Any(library =>
			library.Value<string>("name")?.StartsWith("org.quiltmc:quilt-loader:", StringComparison.OrdinalIgnoreCase) == true) == true;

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
			try
			{
				if (FileUtils.Exists(Path.Combine(directory.FullName, ".pclignore")) ||
					!directory.EnumerateFiles("*.json").Any())
					continue;

				string path = PathUtils.RemoveExtendedPrefix(directory.FullName);
				var instance = new ModMinecraft.McInstance(path.Contains(":") ? path : directory.Name).Load();
				if (CanInstall(instance))
					instances.Add((instance, IsQuilt(instance)));
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Newtonsoft.Json.JsonException)
			{
				Logger.Warn(ex, $"扫描 Mod 预设安装目标时跳过无法读取的版本 {directory.Name}", LogBehavior.None);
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
