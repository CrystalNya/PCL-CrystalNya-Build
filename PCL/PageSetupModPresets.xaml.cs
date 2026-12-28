using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using PCLCS;

namespace PCL;

public partial class PageSetupModPresets : MyPageRight, IRefreshable
{
	private IReadOnlyList<ModPreset> _presets = Array.Empty<ModPreset>();
	private bool _reloading;
	private bool _installing;
	private bool _changingSelection;
	private int _shownSelectionCount;
	private readonly List<MyListItem> _modRows = new();

	public PageSetupModPresets()
	{
		InitializeComponent();
		DisabledPageAnimControls.Add(CardSelect);
		foreach (var chip in PanFilter.Children.OfType<MyRadioButton>())
		{
			chip.LabText.Margin = new Thickness(-2, 0, 8, 0);
		}
		PreviewKeyDown += OnPreviewKeyDown;
		PageEnter += OnPageEnter;
		PageExit += () => ChangeSelection(false);
	}

	private ModPreset SelectedPreset => ComboModPreset.SelectedIndex >= 0 &&
		ComboModPreset.SelectedIndex < _presets.Count
		? _presets[ComboModPreset.SelectedIndex] : null;

	private void OnPageEnter()
	{
		PanBack.ScrollToHome();
		Refresh();
	}

	public void Refresh()
	{
		try
		{
			Reload(SelectedPreset?.Name);
		}
		catch (Exception ex)
		{
			ModPresetUi.ShowError("读取 Mod 预设失败", ex);
		}
	}

	private void Reload(string selectedName = null)
	{
		string previousName = SelectedPreset?.Name;
		_presets = ModPresetStore.Load();
		_reloading = true;
		try
		{
			var names = _presets.Count == 0 ? new[] { "（空）" } : _presets.Select(preset => preset.Name);
			ComboModPreset.ItemsSource = names.Select(name => new MyComboBoxItem
			{
				Content = name,
				HorizontalAlignment = HorizontalAlignment.Stretch
			}).ToArray();
			ComboModPreset.SelectedIndex = Math.Max(Array.FindIndex(_presets.ToArray(), preset =>
				string.Equals(preset.Name, selectedName, StringComparison.OrdinalIgnoreCase)), 0);
		}
		finally
		{
			_reloading = false;
		}
		if (!string.Equals(previousName, SelectedPreset?.Name, StringComparison.OrdinalIgnoreCase))
		{
			ResetFilters();
		}
		RefreshMods();
	}

	private void PresetSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_reloading && PanMods != null)
		{
			ResetFilters();
			RefreshMods();
		}
	}

	private void ResetFilters()
	{
		_changingSelection = true;
		try
		{
			SearchMods.Text = "";
			BtnFilterAll.SetChecked(true, raiseByMouse: false, anime: false);
		}
		finally
		{
			_changingSelection = false;
		}
	}

	private void RefreshMods()
	{
		_modRows.Clear();
		var preset = SelectedPreset;
		if (preset != null)
		{
			foreach (var mod in preset.Mods)
			{
				ResourceProject.Cache.TryGetValue(mod.ProjectId, out var project);
				string logo = project?.Platform == mod.Platform ? project.LogoUrl : null;
				var row = new MyListItem
				{
					Height = 44,
					Title = mod.Name,
					Logo = string.IsNullOrEmpty(logo) ? "pack://application:,,,/images/Icons/NoIcon.png" : logo,
					Info = mod.Platform.ToString(),
					Type = MyListItem.CheckType.CheckBox,
					IsScaleAnimationEnabled = false,
					Focusable = true,
					Tag = mod
				};
				AutomationProperties.SetName(row, $"{mod.Name} · {mod.Platform}");
				row.Changed += (_, e) =>
				{
					if (!_changingSelection)
					{
						RefreshActions(e.RaiseByMouse && row.Checked ? row : null);
					}
				};
				row.KeyDown += (_, args) =>
				{
					if (!args.IsRepeat && args.Key == Key.Space)
					{
						row.SetChecked(!row.Checked, user: true, anime: true);
						args.Handled = true;
					}
				};
				_modRows.Add(row);
			}
		}
		RefreshVisibleMods();
	}

	private void RefreshVisibleMods()
	{
		if (PanMods == null || LabEmpty == null || CardSelect == null || _changingSelection)
		{
			return;
		}

		string query = SearchMods.Text?.Trim() ?? "";
		var matches = _modRows.Where(row => row.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
			row.Info.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
		int modrinth = matches.Count(row => ((ModPresetEntry)row.Tag).Platform == ResourcePlatforms.Modrinth);
		int curseForge = matches.Count - modrinth;
		BtnFilterAll.Text = (query.Length == 0 ? "全部" : "搜索结果") + $" ({matches.Count})";
		BtnFilterModrinth.Text = $"Modrinth ({modrinth})";
		BtnFilterCurseForge.Text = $"CurseForge ({curseForge})";
		BtnFilterModrinth.Visibility = (BtnFilterModrinth.Checked || (modrinth > 0 && curseForge > 0))
			? Visibility.Visible : Visibility.Collapsed;
		BtnFilterCurseForge.Visibility = (BtnFilterCurseForge.Checked || (curseForge > 0 && modrinth > 0))
			? Visibility.Visible : Visibility.Collapsed;

		ResourcePlatforms? platform = BtnFilterModrinth.Checked ? ResourcePlatforms.Modrinth :
			BtnFilterCurseForge.Checked ? ResourcePlatforms.CurseForge : null;
		var visible = new HashSet<MyListItem>(matches.Where(row =>
			!platform.HasValue || ((ModPresetEntry)row.Tag).Platform == platform.Value));
		_changingSelection = true;
		try
		{
			PanMods.Children.Clear();
			foreach (var row in _modRows)
			{
				if (visible.Contains(row))
				{
					PanMods.Children.Add(row);
				}
				else if (row.Checked)
				{
					row.SetChecked(false, user: false, anime: false);
				}
			}
		}
		finally
		{
			_changingSelection = false;
		}

		LabEmpty.Visibility = visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
		LabEmpty.Text = SelectedPreset switch
		{
			null => "暂无预设",
			{ Mods.Count: 0 } => "预设内暂无 Mod",
			_ => "没有匹配的 Mod"
		};
		RefreshActions();
	}

	private void FilterChanged(object sender, bool raiseByMouse)
	{
		RefreshVisibleMods();
	}

	private void SearchModsChanged(object sender, EventArgs e)
	{
		RefreshVisibleMods();
	}

	private void SelectAllClick(object sender, MouseButtonEventArgs e)
	{
		ChangeSelection(PanMods.Children.OfType<MyListItem>().Any(row => !row.Checked));
	}

	private void CancelSelectionClick(object sender, ModBase.RouteEventArgs e)
	{
		ChangeSelection(false);
	}

	private void OnPreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (ComboModPreset.IsDropDownOpen) return;
		if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control &&
			(e.OriginalSource is not System.Windows.Controls.Primitives.TextBoxBase || SearchMods.Text.Length == 0))
		{
			ChangeSelection(true);
			e.Handled = true;
		}
		else if (e.Key == Key.Escape && _shownSelectionCount != 0)
		{
			ChangeSelection(false);
			e.Handled = true;
		}
	}

	private void ChangeSelection(bool selected)
	{
		_changingSelection = true;
		try
		{
			foreach (var row in PanMods.Children.OfType<MyListItem>())
			{
				row.SetChecked(selected, user: false, anime: true);
			}
		}
		finally
		{
			_changingSelection = false;
		}
		RefreshActions();
	}

	private void RefreshActions(FrameworkElement selectedRow = null)
	{
		var preset = SelectedPreset;
		int visible = PanMods.Children.Count;
		int selected = PanMods.Children.OfType<MyListItem>().Count(row => row.Checked);
		ComboModPreset.IsEnabled = BtnManagePreset.IsEnabled = preset != null;
		BtnCreatePreset.ColorType = preset == null ? MyButton.ColorState.Highlight : MyButton.ColorState.Normal;
		BtnSelectAll.IsEnabled = visible > 0;
		BtnSelectAll.Text = visible > 0 && selected == visible ? "取消全选" : "全选";
		BtnInstall.IsEnabled = !_installing && visible > 0;
		BtnInstall.Text = selected > 0 ? "安装所选" : visible < preset?.Mods.Count ? "安装筛选结果" : "安装全部";
		BtnInstallSelected.IsEnabled = !_installing && selected > 0;
		if (selected > 0)
		{
			LabSelect.Text = $"已选择 {selected} 个 Mod";
		}
		ModAnimation.RefreshModSelectionBar(CardSelect, TransSelect, PanBack, SelectionClearance, selected,
			ref _shownSelectionCount, "Mod Preset Sidebar", selectedRow);
	}

	private void FindModClick(object sender, MouseButtonEventArgs e)
	{
		ModMain.FrmMain.PageChange(FormMain.PageType.Download, FormMain.PageSubType.DownloadMod);
	}

	private void CreateClick(object sender, MouseButtonEventArgs e)
	{
		EditName("新建 Mod 预设", ModPresetStore.Create);
	}

	private void ManagePresetClick(object sender, MouseButtonEventArgs e)
	{
		var menu = BtnManagePreset.ContextMenu;
		menu.PlacementTarget = BtnManagePreset;
		menu.IsOpen = true;
	}

	private void RenameClick(object sender, RoutedEventArgs e)
	{
		if (SelectedPreset is ModPreset preset)
		{
			EditName("重命名 Mod 预设", name => ModPresetStore.Rename(preset.Name, name), preset.Name, preset.Name);
		}
	}

	private void DuplicateClick(object sender, RoutedEventArgs e)
	{
		if (SelectedPreset is ModPreset preset)
		{
			EditName("复制 Mod 预设", name => ModPresetStore.Duplicate(preset.Name, name));
		}
	}

	private void EditName(string title, Func<string, bool> edit, string initialName = null, string excludedName = null)
	{
		try
		{
			string name = ModPresetUi.PromptName(_presets, title, initialName, excludedName);
			if (name == null || string.Equals(name, excludedName, StringComparison.Ordinal))
			{
				return;
			}
			if (!edit(name))
			{
				ModMain.Hint("预设列表已变化，请重新选择。", ModMain.HintType.Red);
			}
			Reload(name);
			ComboModPreset.Focus();
		}
		catch (Exception ex)
		{
			ModPresetUi.ShowError(title + "失败", ex);
		}
	}

	private void DeleteClick(object sender, RoutedEventArgs e)
	{
		var preset = SelectedPreset;
		if (preset == null || ModMain.MyMsgBox($"要删除预设「{preset.Name}」吗？已安装的 Mod 会保留。",
			"删除 Mod 预设", "删除", "取消", IsWarn: true) != 1)
		{
			return;
		}

		try
		{
			ModPresetStore.Delete(preset.Name);
			Reload();
		}
		catch (Exception ex)
		{
			ModPresetUi.ShowError("删除 Mod 预设失败", ex);
		}
	}

	private ModPresetEntry[] SelectedMods => PanMods.Children.OfType<MyListItem>()
		.Where(row => row.Checked).Select(row => (ModPresetEntry)row.Tag).ToArray();

	private void RemoveClick(object sender, ModBase.RouteEventArgs e)
	{
		var preset = SelectedPreset;
		var mods = SelectedMods;
		if (preset == null || mods.Length == 0)
		{
			return;
		}

		try
		{
			ModPresetStore.RemoveMods(preset.Name, mods);
			Reload(preset.Name);
		}
		catch (Exception ex)
		{
			ModPresetUi.ShowError("从预设移除 Mod 失败", ex);
		}
	}

	private void InstallClick(object sender, MouseButtonEventArgs e) => Install(selectedOnly: false);

	private void InstallSelectedClick(object sender, ModBase.RouteEventArgs e) => Install(selectedOnly: true);

	private ModPreset GetInstallPreset(bool selectedOnly)
	{
		var preset = SelectedPreset;
		if (preset == null) return null;
		var entries = SelectedMods;
		if (!selectedOnly && entries.Length == 0)
			entries = PanMods.Children.OfType<MyListItem>().Select(row => (ModPresetEntry)row.Tag).ToArray();
		return entries.Length == 0 ? null : new ModPreset(preset.Name, entries);
	}

	private async void Install(bool selectedOnly)
	{
		if (_installing) return;
		var preset = GetInstallPreset(selectedOnly);
		if (preset == null) return;
		_installing = true;
		RefreshActions();
		try
		{
			await ModPresetUi.InstallAsync(preset);
		}
		catch (Exception ex)
		{
			ModPresetUi.ShowError("安装 Mod 预设失败", ex);
		}
		finally
		{
			_installing = false;
			RefreshActions();
		}
	}
}
