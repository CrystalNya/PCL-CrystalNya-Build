using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using CrystalNyaCore.Wpf;
using Microsoft.VisualBasic.CompilerServices;
using PCL.My;
using PCLCS;

namespace PCL;

[DesignerGenerated]
public partial class PageInstanceMod : MyPageRight, IRefreshable, IComponentConnector
{
	public enum FilterType
	{
		All,
		Enabled,
		Disabled,
		CanUpdate
	}


	private bool IsLoad;

	public ConcurrentDictionary<string, MyLocalModItem> ModItems;

	private int BottomBarShownCount;

	public List<string> SelectedMods;

	private bool _addingToPreset;

	private FilterType _Filter;

	internal static readonly ConcurrentDictionary<string, byte> UpdatingInstanceModFolders = new(StringComparer.OrdinalIgnoreCase);

	private List<LocalResourceFile> SearchResult;

	public FilterType Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			if (_Filter != value)
			{
				_Filter = value;
				switch (value)
				{
				case FilterType.All:
					BtnFilterAll.Checked = true;
					break;
				case FilterType.Enabled:
					BtnFilterEnabled.Checked = true;
					break;
				case FilterType.Disabled:
					BtnFilterDisabled.Checked = true;
					break;
				default:
					BtnFilterCanUpdate.Checked = true;
					break;
				}
				RefreshUI();
			}
		}
	}

	public bool IsSearching => !string.IsNullOrWhiteSpace(SearchBox.Text);

	public PageInstanceMod()
	{
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			PageOther_Loaded();
		};
		Initialized += (object a0, EventArgs a1) =>
		{
			LoaderInit();
		};
		PageExit += UnselectedAllWithAnimation;
		PreviewKeyDown += (_, e) =>
		{
			if (e.Key != Key.Escape || Keyboard.Modifiers != ModifierKeys.None || SelectedMods.Count == 0) return;
			ChangeAllSelected(false);
			e.Handled = true;
		};
		IsLoad = false;
		ModItems = new ConcurrentDictionary<string, MyLocalModItem>();
		BottomBarShownCount = 0;
		SelectedMods = new List<string>();
		_Filter = FilterType.All;
		InitializeComponent();
		DisabledPageAnimControls.Add(CardSelect);
		WireEvents();
	}

	public void PageOther_Loaded()
	{
		if (ModMain.FrmMain.PageLast.Page != FormMain.PageType.ResourceDetail)
		{
			PanBack.ScrollToHome();
		}
		ModAnimation.AniControlEnabled++;
		try
		{
			SelectedMods.Clear();
			ReloadModList();
			ChangeAllSelected(Value: false);
		}
		finally
		{
			ModAnimation.AniControlEnabled--;
		}
		if (IsLoad) return;
		IsLoad = true;
		ModMain.FrmMain.KeyDown += FrmMain_KeyDown;
		foreach (MyRadioButton child in PanFilter.Children)
		{
			child.LabText.Margin = new Thickness(-2.0, 0.0, 8.0, 0.0);
		}
	}

	public void ReloadModList(bool ForceReload = false)
	{
		if (LoaderRun(ForceReload ? ModLoader.LoaderFolderRunType.ForceRun : ModLoader.LoaderFolderRunType.RunOnUpdated))
		{
			Logger.Info("已刷新 Mod 列表", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
			Filter = FilterType.All;
			PanBack.ScrollToHome();
			SearchBox.Text = "";
		}
	}

	private void RefreshSelf()
	{
		Refresh();
	}

	void IRefreshable.Refresh()
	{
		//ILSpy generated this explicit interface implementation from .override directive in RefreshSelf
		this.RefreshSelf();
	}

	public static void Refresh()
	{
		try
		{
			ResourceProject.Cache.Clear();
			ResourceVersion.ProjectFilesCache.Clear();
			FileUtils.Delete(ModBase.PathTemp + "Cache\\LocalMod.json", false);
			Logger.Info("由于点击刷新按钮，清理本地 Mod 信息缓存", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, "强制刷新时清理本地 Mod 信息缓存失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
			ProjectData.ClearProjectError();
		}
		if (ModMain.FrmInstanceMod != null)
		{
			ModMain.FrmInstanceMod.ReloadModList(ForceReload: true);
		}
		ModMain.FrmInstanceLeft.ItemMod.Checked = true;
		ModMain.Hint("正在刷新……", ModMain.HintType.Blue, Log: false);
	}

	private void LoaderInit()
	{
		PageLoaderInit(Load, PanLoad, PanAllBack, null, LocalResourceLoaders.LocalResourceLoader, (ModLoader.LoaderTask<string, List<LocalResourceFile>> a0) =>
		{
			LoadUIFromLoaderOutput();
		}, null, AutoRun: false);
	}

	private void Load_Click(object sender, MouseButtonEventArgs e)
	{
		if (LocalResourceLoaders.LocalResourceLoader.State == ModBase.LoadState.Failed)
		{
			LoaderRun(ModLoader.LoaderFolderRunType.ForceRun);
		}
	}

	public bool LoaderRun(ModLoader.LoaderFolderRunType Type)
	{
		return ModLoader.LoaderFolderRun(LocalResourceLoaders.LocalResourceLoader, PageInstanceLeft.Instance.PathIndie + "mods\\", Type);
	}

	private void LoadUIFromLoaderOutput()
	{
		try
		{
			var mods = LocalResourceLoaders.LocalResourceLoader.Output ?? new List<LocalResourceFile>();
			ModItems.Clear();
			SelectedMods.Clear();
			SearchResult = null;
			foreach (var mod in mods)
			{
				ModItems[mod.EnabledName] = McModListItem(mod);
			}
			PanBack.Visibility = mods.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
			PanEmpty.Visibility = mods.Count > 0 ? Visibility.Collapsed : Visibility.Visible;
			SearchBox.Text = "";
			Filter = FilterType.All;
			RefreshUI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "加载 Mod 列表 UI 失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private MyLocalModItem McModListItem(LocalResourceFile Entry)
	{
		ModAnimation.AniControlEnabled++;
		try
		{
			var row = new MyLocalModItem
			{
				SnapsToDevicePixels = true,
				Entry = Entry,
				ButtonHandler = McModContent,
				Checked = SelectedMods.Contains(Entry.EnabledName)
			};
			Entry.OnUpdate += _ => ModBase.RunInUi(row.Refresh);
			return row;
		}
		finally
		{
			ModAnimation.AniControlEnabled--;
		}
	}

	private void McModContent(MyLocalModItem sender, EventArgs e)
	{
		sender.Changed += (object a0, ModBase.RouteEventArgs a1) =>
		{
			CheckChanged((MyLocalModItem)a0, a1);
		};
		sender.Click += (object a0, MouseButtonEventArgs a1) =>
		{
			((VB_0024AnonymousDelegate_16<MyLocalModItem, EventArgs>)((MyLocalModItem ss, EventArgs ee) =>
			{
				ss.Checked = !ss.Checked;
			}))((MyLocalModItem)a0, a1);
		};
		MyIconButton myIconButton = new MyIconButton
		{
			LogoScale = 1.05,
			Logo = "M889.018182 418.909091H884.363636V316.509091a93.090909 93.090909 0 0 0-99.607272-89.832727h-302.545455l-93.090909-76.334546A46.545455 46.545455 0 0 0 358.865455 139.636364H146.152727A93.090909 93.090909 0 0 0 46.545455 229.469091V837.818182a46.545455 46.545455 0 0 0 46.545454 46.545454 46.545455 46.545455 0 0 0 16.756364-3.258181 109.381818 109.381818 0 0 0 25.134545 3.258181h586.472727a85.178182 85.178182 0 0 0 87.04-63.301818l163.374546-302.545454a46.545455 46.545455 0 0 0 5.585454-21.876364A82.385455 82.385455 0 0 0 889.018182 418.909091z m-744.727273-186.181818h198.283636l93.09091 76.334545a46.545455 46.545455 0 0 0 29.323636 10.705455h319.301818a12.101818 12.101818 0 0 1 6.516364 0V418.909091H302.545455a85.178182 85.178182 0 0 0-87.04 63.301818L139.636364 622.778182V232.727273a19.549091 19.549091 0 0 1 6.516363 0z m578.094546 552.029091a27.461818 27.461818 0 0 0-2.792728 6.516363H154.530909l147.083636-272.290909a27.461818 27.461818 0 0 0 2.792728-6.981818h565.061818z",
			Tag = sender
		};
		myIconButton.ToolTip = "打开文件位置";
		myIconButton.Click += (object a0, EventArgs a1) =>
		{
			Open_Click((MyIconButton)a0, a1);
		};
		MyIconButton myIconButton2 = new MyIconButton
		{
			LogoScale = 1.0,
			Logo = "M512 917.333333c223.861333 0 405.333333-181.472 405.333333-405.333333S735.861333 106.666667 512 106.666667 106.666667 288.138667 106.666667 512s181.472 405.333333 405.333333 405.333333z m0 106.666667C229.226667 1024 0 794.773333 0 512S229.226667 0 512 0s512 229.226667 512 512-229.226667 512-512 512z m-32-597.333333h64a21.333333 21.333333 0 0 1 21.333333 21.333333v320a21.333333 21.333333 0 0 1-21.333333 21.333333h-64a21.333333 21.333333 0 0 1-21.333333-21.333333V448a21.333333 21.333333 0 0 1 21.333333-21.333333z m0-192h64a21.333333 21.333333 0 0 1 21.333333 21.333333v64a21.333333 21.333333 0 0 1-21.333333 21.333333h-64a21.333333 21.333333 0 0 1-21.333333-21.333333v-64a21.333333 21.333333 0 0 1 21.333333-21.333333z",
			Tag = sender
		};
		myIconButton2.ToolTip = "详情";
		myIconButton2.Click += Info_Click;
		sender.MouseRightButtonUp += Info_Click;
		MyIconButton myIconButton3 = new MyIconButton
		{
			LogoScale = 1.0,
			Logo = "M520.192 0C408.43 0 317.44 82.87 313.563 186.734H52.736c-29.038 0-52.663 21.943-52.663 49.079s23.625 49.152 52.663 49.152h58.075v550.473c0 103.35 75.118 187.757 167.717 187.757h472.43c92.599 0 167.716-83.894 167.716-187.757V285.477h52.59c29.038 0 52.59-21.943 52.663-49.08-0.073-27.135-23.625-49.151-52.663-49.151H726.235C723.237 83.017 631.955 0 520.192 0zM404.846 177.957c3.803-50.03 50.176-89.015 107.447-89.015 57.197 0 103.57 38.985 106.788 89.015H404.92zM284.379 933.669c-33.353 0-69.997-39.351-69.997-95.525v-549.01H833.39v549.522c0 56.247-36.645 95.525-69.998 95.525H284.379v-0.512z M357.23 800.695a48.274 48.274 0 0 0 47.616-49.006V471.7a48.274 48.274 0 0 0-47.543-49.08 48.274 48.274 0 0 0-47.69 49.006V751.69c0 27.282 20.846 49.006 47.617 49.006z m166.62 0a48.274 48.274 0 0 0 47.688-49.006V471.7a48.274 48.274 0 0 0-47.689-49.08 48.274 48.274 0 0 0-47.543 49.006V751.69c0 27.282 21.431 49.006 47.543 49.006z m142.92 0a48.274 48.274 0 0 0 47.543-49.006V471.7a48.274 48.274 0 0 0-47.543-49.08 48.274 48.274 0 0 0-47.616 49.006V751.69c0 27.282 20.773 49.006 47.543 49.006z",
			Tag = sender
		};
		myIconButton3.ToolTip = "删除";
		myIconButton3.Click += (object a0, EventArgs a1) =>
		{
			Delete_Click((MyIconButton)a0, a1);
		};
		MyIconButton myIconButton4 = new MyIconButton
		{
			LogoScale = 1.0,
			Logo = (sender.Entry.IsEnabled ? "M508 990.4c-261.6 0-474.4-212-474.4-474.4S246.4 41.6 508 41.6s474.4 212 474.4 474.4S769.6 990.4 508 990.4zM508 136.8c-209.6 0-379.2 169.6-379.2 379.2 0 209.6 169.6 379.2 379.2 379.2s379.2-169.6 379.2-379.2C887.2 306.4 717.6 136.8 508 136.8zM697.6 563.2 318.4 563.2c-26.4 0-47.2-21.6-47.2-47.2 0-26.4 21.6-47.2 47.2-47.2l379.2 0c26.4 0 47.2 21.6 47.2 47.2C744.8 542.4 724 563.2 697.6 563.2z" : "M512 0a512 512 0 1 0 512 512A512 512 0 0 0 512 0z m0 921.6a409.6 409.6 0 1 1 409.6-409.6 409.6 409.6 0 0 1-409.6 409.6z M716.8 339.968l-256 253.44L328.192 460.8A51.2 51.2 0 0 0 256 532.992l168.448 168.96a51.2 51.2 0 0 0 72.704 0l289.28-289.792A51.2 51.2 0 0 0 716.8 339.968z"),
			Tag = sender
		};
		myIconButton4.ToolTip = (sender.Entry.IsEnabled ? "禁用" : "启用");
		myIconButton4.Click += (object a0, EventArgs a1) =>
		{
			ED_Click((MyIconButton)a0, a1);
		};
		sender.Buttons = new MyIconButton[4] { myIconButton2, myIconButton, myIconButton4, myIconButton3 };
	}

	private IEnumerable<LocalResourceFile> SearchResults =>
		(IsSearching ? SearchResult : LocalResourceLoaders.LocalResourceLoader.Output) ?? Enumerable.Empty<LocalResourceFile>();

	private IEnumerable<LocalResourceFile> SelectedEntries => PanList.Children.OfType<MyLocalModItem>()
		.Where(row => row.Checked).Select(row => row.Entry);

	public void RefreshUI()
	{
		if (PanList == null) return;

		var selected = new HashSet<string>(SelectedMods, StringComparer.Ordinal);
		ModAnimation.AniControlEnabled++;
		try
		{
			// A collapsed panel still retains its children and can be reached by keyboard selection.
			PanList.Children.Clear();
			foreach (var mod in SearchResults)
			{
				if (!CanPassFilter(mod) || !ModItems.TryGetValue(mod.EnabledName, out var row)) continue;
				row.Checked = selected.Contains(mod.EnabledName);
				PanList.Children.Add(row);
			}
			PanList.Visibility = PanList.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
			LabNoMatches.Visibility = PanList.Children.Count == 0 && ModItems.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
		}
		finally
		{
			ModAnimation.AniControlEnabled--;
		}
		RefreshBars();
	}

	public void RefreshBars() => RefreshBarsForSelection(null);

	private void RefreshBarsForSelection(FrameworkElement selectedRow)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		checked
		{
			foreach (LocalResourceFile item in SearchResults)
			{
				num++;
				if (item.HasUpdate)
				{
					num3++;
				}
				if (item.IsEnabled)
				{
					num2++;
				}
			}
			int num4 = num - num2;
			BtnFilterAll.Text = (IsSearching ? "搜索结果" : "全部") + $" ({num})";
			BtnFilterCanUpdate.Text = $"可更新 ({num3})";
			BtnFilterCanUpdate.Visibility = ((Filter != FilterType.CanUpdate && num3 <= 0) ? Visibility.Collapsed : Visibility.Visible);
			BtnFilterEnabled.Text = $"启用 ({num2})";
			BtnFilterEnabled.Visibility = ((Filter != FilterType.Enabled && (num2 <= 0 || num2 >= num)) ? Visibility.Collapsed : Visibility.Visible);
			BtnFilterDisabled.Text = $"禁用 ({num4})";
			BtnFilterDisabled.Visibility = ((Filter != FilterType.Disabled && num4 <= 0) ? Visibility.Collapsed : Visibility.Visible);
			var selected = SelectedEntries.ToArray();
			SelectedMods.Clear();
			SelectedMods.AddRange(selected.Select(mod => mod.EnabledName));
			int count = selected.Length;
			BtnManageSelectAll.IsEnabled = PanList.Children.Count > 0;
			BtnManageSelectAll.Text = count > 0 && count == PanList.Children.Count ? "取消全选" : "全选";
			BtnSelectAddPreset.IsEnabled = count > 0 && !_addingToPreset;
			BtnSelectDisable.IsEnabled = selected.Any(mod => mod.IsEnabled);
			BtnSelectEnable.IsEnabled = selected.Any(mod => !mod.IsEnabled);
			BtnSelectUpdate.IsEnabled = selected.Any(mod => mod.HasUpdate);
			if (count > 0)
			{
				LabSelect.Text = $"已选择 {count} 个文件";
			}
			ModAnimation.RefreshModSelectionBar(CardSelect, TransSelect, PanBack, SelectionClearance, count, ref BottomBarShownCount,
				"Mod Sidebar", selectedRow);
		}
	}

	private void BtnManageOpen_Click(object sender, EventArgs e)
	{
		try
		{
			DirectoryUtils.Create(PageInstanceLeft.Instance.PathIndie + "mods\\");
			ModBase.OpenExplorer(PageInstanceLeft.Instance.PathIndie + "mods\\");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "打开 Mods 文件夹失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnManageSelectAll_Click(object sender, MouseButtonEventArgs e)
	{
		ChangeAllSelected(SelectedMods.Count < PanList.Children.Count);
	}

	private void BtnManageInstall_Click(object sender, MouseButtonEventArgs e)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = Dialogs.SelectFile("选择要安装的 Mod", true, (string)null, (OneOf<IEnumerable<ValueTuple<string[], string>>, string>?)OneOf<IEnumerable<(string[], string)>, string>.FromT1((IEnumerable<(string[], string)>)new (string[], string)[1] { (new string[4] { "jar", "litemod", "disabled", "old" }, "Mod 文件") }));
		if (list.Any())
		{
			InstallMods(list);
		}
	}

	public static bool InstallMods(IEnumerable<string> FilePathList)
	{
		var files = FilePathList.Select(path => (Path: path, Name: ModFileTransfer.InstallName(path))).ToArray();
		if (files.Length == 0 || files[0].Name == null) return false;
		if (files.Any(file => file.Name == null))
		{
			ModMain.Hint("所选文件中包含非 Mod 文件，请分开安装。", ModMain.HintType.Red);
			return true;
		}
		if (files.Any(file => file.Path.IndexOf(@":\$RECYCLE.BIN\", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			ModMain.Hint("请先将文件从回收站还原，再尝试安装！", ModMain.HintType.Red);
			return true;
		}
		if (files.Select(file => file.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != files.Length)
		{
			ModMain.Hint("所选 Mod 安装后会重名，请分开安装。", ModMain.HintType.Red);
			return true;
		}

		bool inSettings = ModMain.FrmMain.PageCurrent == FormMain.PageType.InstanceSetup;
		bool inModManager = inSettings && ModMain.FrmMain.PageCurrentSub == FormMain.PageSubType.InstanceMod;
		var instance = inSettings ? PageInstanceLeft.Instance : ModMinecraft.McInstanceSelected;
		if (ModMain.FrmMain.PageCurrent == FormMain.PageType.InstanceSelect || instance is null || !instance.Modable)
		{
			ModMain.Hint("若要安装 Mod，请先选择一个可以安装 Mod 的版本！");
			return true;
		}
		if (!inModManager && ModMain.MyMsgBox($"是否要将 {files.Length} 个 Mod 安装到 {instance.Name}？", "Mod 安装确认", "确定", "取消") != 1)
			return true;

		string folder = instance.PathIndie + "mods\\";
		try
		{
			foreach (var file in files)
			{
				ModFileTransfer.CopyIntoPlace(file.Path, Path.Combine(folder, file.Name));
			}
			ModMain.Hint(files.Length == 1 ? $"已安装 {files[0].Name}！" : $"已安装 {files.Length} 个 Mod！", ModMain.HintType.Green);
		}
		catch (Exception ex)
		{
			Logger.Error(ex, "复制 Mod 文件失败", (LogBehavior)3, "PageInstanceMod.xaml.cs");
		}
		finally
		{
			if (inModManager) ModLoader.LoaderFolderRun(LocalResourceLoaders.LocalResourceLoader, folder, ModLoader.LoaderFolderRunType.ForceRun);
		}
		return true;
	}

	private async void InstallPresetClick(object sender, MouseButtonEventArgs e)
	{
		if (!BtnManagePreset.IsEnabled) return;
		BtnManagePreset.IsEnabled = BtnHintPreset.IsEnabled = false;
		try
		{
			await ModPresetUi.InstallForCurrentInstanceAsync(PageInstanceLeft.Instance);
		}
		catch (Exception ex)
		{
			ModPresetUi.ShowError("安装 Mod 预设失败", ex);
		}
		finally
		{
			BtnManagePreset.IsEnabled = BtnHintPreset.IsEnabled = true;
		}
	}

	private void BtnManageDownload_Click(object sender, MouseButtonEventArgs e)
	{
		PageResource.TargetInstance = PageInstanceLeft.Instance;
		PageResource.TargetName = SearchBox.Text;
		ModMain.FrmMain.PageChange(FormMain.PageType.Download, FormMain.PageSubType.DownloadMod);
	}

	public void CheckChanged(MyLocalModItem sender, ModBase.RouteEventArgs e)
	{
		if (ModAnimation.AniControlEnabled != 0 || sender.Parent != PanList) return;
		RefreshBarsForSelection(sender.Checked ? sender : null);
	}

	private void ChangeAllSelected(bool Value)
	{
		ModAnimation.AniControlEnabled++;
		try
		{
			foreach (var row in PanList.Children.OfType<MyLocalModItem>())
			{
				row.Checked = Value;
			}
		}
		finally
		{
			ModAnimation.AniControlEnabled--;
		}
		RefreshBars();
	}

	private void UnselectedAllWithAnimation()
	{
		int aniControlEnabled = ModAnimation.AniControlEnabled;
		ModAnimation.AniControlEnabled = 0;
		try
		{
			ChangeAllSelected(Value: false);
		}
		finally
		{
			ModAnimation.AniControlEnabled = aniControlEnabled;
		}
	}

	private void FrmMain_KeyDown(object sender, KeyEventArgs e)
	{
		if (ModMain.FrmMain.PageRight != this || !PanList.IsVisible ||
		    e.Key != Key.A || Keyboard.Modifiers != ModifierKeys.Control ||
		    e.OriginalSource is System.Windows.Controls.Primitives.TextBoxBase) return;
		ChangeAllSelected(Value: true);
		e.Handled = true;
	}

	private void SearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (SearchBox.Text.Length == 0 && PanList.IsVisible &&
		    Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.A)
		{
			ChangeAllSelected(Value: true);
			e.Handled = true;
		}
	}

	private bool CanPassFilter(LocalResourceFile CheckingMod)
	{
		return Filter switch
		{
			FilterType.All => true, 
			FilterType.Enabled => CheckingMod.IsEnabled, 
			FilterType.Disabled => !CheckingMod.IsEnabled, 
			FilterType.CanUpdate => CheckingMod.HasUpdate, 
			_ => false, 
		};
	}

	private void ChangeFilter(MyRadioButton sender, bool raiseByMouse)
	{
		Filter = (FilterType)Conversions.ToInteger(sender.Tag);
	}

	private void BtnSelectED_Click(MyIconTextButton sender, ModBase.RouteEventArgs e)
	{
		EDMods(SelectedEntries, !sender.Equals(BtnSelectDisable));
		ChangeAllSelected(Value: false);
	}

	private void EDMods(IEnumerable<LocalResourceFile> ModList, bool IsEnable)
	{
		bool failed = false;
		foreach (var item in ModList.ToArray())
		{
			if (item.IsEnabled == IsEnable) continue;
			string source = item.File.FullName;
			string destination = IsEnable ? item.EnabledFullName : PathUtils.RemoveExtendedPrefix(source) +
				(FileUtils.Exists(source + ".old") ? ".old" : ".disabled");
			try
			{
				if (FileUtils.Exists(destination))
				{
					if (!FileUtils.Exists(source))
					{
						failed = true;
						continue;
					}
					if (CryptographyUtils.ComputeFileHash(source, (CryptographyUtils.HashMethod)0) !=
					    CryptographyUtils.ComputeFileHash(destination, (CryptographyUtils.HashMethod)0))
					{
						ModMain.MyMsgBox($"目前同时存在启用和禁用的两个 Mod 文件：\r\n - {PathUtils.GetLastPart(destination)}\r\n - {item.File.Name}\r\n\r\n" +
							"注意，这两个文件的内容并不相同。\r\n在手动删除或重命名其中一个文件后，才能继续操作。", "存在文件冲突");
						continue;
					}
				}
				FileUtils.Move(source, destination);
			}
			catch (Exception ex)
			{
				Logger.Warn(ex, $"重命名 Mod 失败（{source}）", (LogBehavior)1, "PageInstanceMod.xaml.cs");
				failed = true;
				continue;
			}

			var renamed = new LocalResourceFile(destination);
			renamed.FromJson(item.ToJson());
			var mods = LocalResourceLoaders.LocalResourceLoader.Output;
			int index = mods.IndexOf(item);
			if (index >= 0)
			{
				mods[index] = renamed;
				ModItems[item.EnabledName] = McModListItem(renamed);
			}
		}
		SearchRun();
		if (failed)
		{
			ModMain.Hint("由于文件被占用，Mod 的状态切换失败，请尝试关闭正在运行的游戏后再试！", ModMain.HintType.Red);
			ReloadModList(ForceReload: true);
		}
		LoaderRun(ModLoader.LoaderFolderRunType.UpdateOnly);
	}

	private void BtnSelectUpdate_Click()
	{
		var list = SelectedEntries.Where(mod => mod.HasUpdate).ToList();
		if (list.Any())
		{
			UpdateMods(list);
			ChangeAllSelected(Value: false);
		}
	}

	public void UpdateMods(IEnumerable<LocalResourceFile> ModList)
	{
		var instance = PageInstanceLeft.Instance;
		if (instance is null) return;
		var updates = ModList.Select(mod => (Mod: mod, Version: mod.UpdateFile))
			.Where(item => ModFileTransfer.CanDownload(item.Version)).ToList();
		if (updates.Count == 0)
		{
			ModMain.Hint("没有可下载的 Mod 更新。");
			return;
		}
		if (!Settings.Get<bool>("HintUpdateMod") || updates.Count >= 15)
		{
			if (ModMain.MyMsgBox("新版本 Mod 可能不兼容旧存档或者其他 Mod，这可能导致游戏崩溃，甚至永久损坏存档！\r\n" +
				"如果你在游玩整合包，请千万不要自行更新 Mod！\r\n\r\n在更新前，请先备份存档，并检查 Mod 的更新日志。",
				"Mod 更新警告", "我已了解风险，继续更新", "取消", "", IsWarn: true) != 1) return;
			Settings.Set("HintUpdateMod", true);
		}

		string folder = instance.PathIndie + "mods\\";
		try
		{
			var downloads = new List<ModNet.NetFile>();
			var replacements = new List<(string Cache, string Original, string Destination)>();
			var targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var (mod, version) in updates)
			{
				string name = ModFileTransfer.UpdateName(mod, version.FileName);
				string destination = Path.Combine(mod.File.DirectoryName, name);
				if (!targets.Add(destination)) throw new IOException($"多个 Mod 的更新文件重名：{name}");
				ModFileTransfer.CheckUpdate(mod.File.FullName, destination);
				string cache = Path.Combine(ModBase.PathTemp, "mods", Guid.NewGuid().ToString("N") + ".tmp");
				downloads.Add(version.ToNetFile(cache, ResourceVersion.DownloadReason.Update, instance.Version.VanillaName, instance.Version.ModLoaders));
				replacements.Add((cache, mod.File.FullName, destination));
			}

			var steps = new List<ModLoader.LoaderBase>
			{
				new ModNet.LoaderDownload("下载新版 Mod 文件", downloads) { ProgressWeight = downloads.Count * 1.5 },
				new ModLoader.LoaderTask<int, int>("替换旧版 Mod 文件", task =>
				{
					// 下载器校验通过后，再检查整批文件是否仍在，避免缺少缓存时先删除旧版。
					foreach (var file in replacements)
					{
						if (!FileUtils.Exists(file.Cache)) throw new IOException($"找不到已下载的文件：{Path.GetFileName(file.Destination)}");
						ModFileTransfer.CheckUpdate(file.Original, file.Destination);
					}
					foreach (var file in replacements)
					{
						if (task.IsCanceled) return;
						ModFileTransfer.CopyIntoPlace(file.Cache, file.Destination, file.Original);
					}
				})
			};
			var loader = new ModLoader.LoaderCombo<IEnumerable<LocalResourceFile>>("Mod 更新：" + instance.Name, steps);
			loader.OnStateChangedUi += (sender, state, _) =>
			{
				if (state is not (ModBase.LoadState.Finished or ModBase.LoadState.Failed or ModBase.LoadState.Canceled)) return;
				UpdatingInstanceModFolders.TryRemove(folder, out var ignored);
				ModBase.RunInNewThread(() =>
				{
					foreach (var file in replacements)
					{
						try { FileUtils.Delete(file.Cache, false); }
						catch (Exception ex) { Logger.Warn(ex, "清理 Mod 更新缓存失败", (LogBehavior)1, "PageInstanceMod.xaml.cs"); }
					}
				}, "Clean Mod Update Cache", ThreadPriority.BelowNormal);

				switch (state)
				{
					case ModBase.LoadState.Finished:
						ModMain.Hint(replacements.Count == 1 ? $"已成功更新 {Path.GetFileName(replacements[0].Destination)}！" :
							$"已成功更新 {replacements.Count} 个 Mod！", ModMain.HintType.Green);
						break;
					case ModBase.LoadState.Failed:
						ModMain.Hint("Mod 更新失败：" + ExceptionExtensions.GetDisplay(sender.Error, false), ModMain.HintType.Red);
						break;
					case ModBase.LoadState.Canceled:
						ModMain.Hint("Mod 更新已中止！");
						break;
				}
			};
			if (!UpdatingInstanceModFolders.TryAdd(folder, 0))
			{
				ModMain.Hint("该版本的 Mod 正在更新，请稍后再试。");
				return;
			}
			try
			{
				loader.Start();
			}
			catch
			{
				UpdatingInstanceModFolders.TryRemove(folder, out _);
				throw;
			}
			ModLoader.LoaderTaskbarAdd(loader);
			ModMain.FrmMain.BtnExtraDownload.ShowRefresh();
			ModMain.FrmMain.BtnExtraDownload.Ribble();
			ReloadModList(ForceReload: true);
		}
		catch (Exception ex)
		{
			Logger.Warn(ex, "初始化 Mod 更新失败", (LogBehavior)1, "PageInstanceMod.xaml.cs");
			ModMain.Hint("无法开始更新：" + ex.Message, ModMain.HintType.Red);
		}
	}

	private async void BtnSelectAddPreset_Click(object sender, ModBase.RouteEventArgs e)
	{
		var current = LocalResourceLoaders.LocalResourceLoader.Output;
		if (_addingToPreset || current == null)
			return;

		var selected = SelectedEntries.ToArray();
		if (selected.Length == 0)
			return;

		_addingToPreset = true;
		BtnSelectAddPreset.IsEnabled = false;
		try
		{
			var online = LocalResourceLoaders.LocalResourceOnlineLoader;
			bool StillHere() => ModMain.FrmMain?.PageRight == this &&
				ReferenceEquals(LocalResourceLoaders.LocalResourceLoader.Output, current);
			bool Identifying() => online.State == ModBase.LoadState.Loading &&
				ReferenceEquals(online.Input.ModList, current) && selected.Any(mod => !ModPresetUi.CanAddProject(mod.Project));

			if (Identifying())
			{
				ModMain.Hint("正在识别所选 Mod 的平台来源……", Log: false);
				while (StillHere() && Identifying())
					await Task.Delay(100);
			}
			if (StillHere())
				ModPresetUi.AddProjects(selected.Select(mod => mod.Project).ToArray());
		}
		catch (Exception ex)
		{
			ModPresetUi.ShowError("加入 Mod 预设失败", ex);
		}
		finally
		{
			_addingToPreset = false;
			BtnSelectAddPreset.IsEnabled = SelectedMods.Count > 0;
		}
	}

	private void BtnSelectDelete_Click()
	{
		DeleteMods(SelectedEntries);
		ChangeAllSelected(Value: false);
	}

	private void DeleteMods(IEnumerable<LocalResourceFile> ModsToDelete)
	{
		try
		{
			var targets = ModsToDelete.ToArray();
			if (targets.Length == 0) return;

			bool recycle = !MyWpfExtension.Computer.Keyboard.ShiftKeyDown;
			bool failed = false;
			bool hasOtherCopy = false;
			foreach (var mod in targets)
			{
				try
				{
					// The loader shows one row even if a disabled copy also exists.
					if (FileUtils.Delete(mod.File.FullName, recycle) == null)
						failed = true;
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex)
				{
					Logger.Error(ex, $"删除 Mod 失败（{mod.File.FullName}）", (LogBehavior)3, "PageInstanceMod.xaml.cs");
					failed = true;
					continue;
				}

				LocalResourceLoaders.LocalResourceLoader.Output.Remove(mod);
				ModItems.TryRemove(mod.EnabledName, out _);
				hasOtherCopy |= FileUtils.Exists(mod.EnabledFullName) || FileUtils.Exists(mod.EnabledFullName + ".old") ||
				                FileUtils.Exists(mod.EnabledFullName + ".disabled");
			}

			SearchRun();
			if (hasOtherCopy || failed || LocalResourceLoaders.LocalResourceLoader.Output.Count == 0)
			{
				ReloadModList(ForceReload: true);
			}
			if (failed)
			{
				ModMain.Hint("部分 Mod 删除失败，请确认文件是否存在或被占用。", ModMain.HintType.Red);
				return;
			}

			ModMain.Hint(targets.Length == 1 ? $"已删除 {targets[0].File.Name}！" : $"已删除 {targets.Length} 个文件！",
				ModMain.HintType.Green);
		}
		catch (OperationCanceledException ex5)
		{
			ProjectData.SetProjectError(ex5);
			OperationCanceledException ex6 = ex5;
			Logger.Warn((Exception)ex6, "删除 Mod 被主动取消", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
			ReloadModList(ForceReload: true);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			Logger.Error(ex8, "删除 Mod 出现未知错误", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
			ReloadModList(ForceReload: true);
			ProjectData.ClearProjectError();
		}
		LoaderRun(ModLoader.LoaderFolderRunType.UpdateOnly);
	}

	private void BtnSelectCancel_Click()
	{
		ChangeAllSelected(Value: false);
	}

	public void Info_Click(object sender, EventArgs e)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				LocalResourceFile entry = ((MyLocalModItem)((sender is MyIconButton) ? NewLateBinding.LateGet(sender, null, "Tag", new object[0], null, null, null) : sender)).Entry;
				if ((object)entry.Project != null)
				{
					ModMain.FrmMain.PageChange(new FormMain.PageStackData
					{
						Page = FormMain.PageType.ResourceDetail,
						Additional = new object[5]
						{
							entry.Project,
							new List<string>(),
							PageInstanceLeft.Instance.Version.VanillaName,
							PageInstanceLeft.Instance.Version.ModLoaders,
							(object)(ResourceTypes)1
						}
					});
					return;
				}
				List<string> list = new List<string>();
				if (entry.Description != null)
				{
					list.Add(entry.Description + "\r\n");
				}
				list.Add("文件：" + entry.File.Name + "（" + StringUtils.FormatByteSize(entry.File.Length) + "）");
				if (entry.Version != null)
				{
					list.Add("版本：" + entry.Version);
				}
				List<string> list2 = new List<string>();
				if (list2.Any())
				{
					list.Add("");
					list.AddRange(list2);
				}
				string text = entry.Display.Replace(" ", "+");
				string text2 = text.Substring(0, 1);
				int num = text.Count() - 1;
				for (int i = 1; i <= num; i++)
				{
					bool flag = StringExtensions.Lower(text[i - 1].ToString()).Equals(text[i - 1].ToString());
					bool flag2 = StringExtensions.Lower(text[i].ToString()).Equals(text[i].ToString());
					if (flag && !flag2)
					{
						text2 += "+";
					}
					text2 += Conversions.ToString(text[i]);
				}
				text2 = text2.Replace("++", "+").Replace("pti+Fine", "ptiFine");
				if (ModMain.MyMsgBox(EnumerableExtensions.Join((IEnumerable)list, "\r\n"), entry.Display, "百科搜索", "返回") == 1)
				{
					ModBase.OpenWebsite("https://www.mcmod.cn/s?key=" + text2 + "&site=all&filter=0");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, "获取 Mod 详情失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
				ProjectData.ClearProjectError();
			}
		}
	}

	public void Open_Click(MyIconButton sender, EventArgs e)
	{
		try
		{
			ModBase.OpenExplorer(((MyLocalModItem)sender.Tag).Entry.File.FullName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "打开 Mod 文件位置失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceMod.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	public void Delete_Click(MyIconButton sender, EventArgs e)
	{
		MyLocalModItem myLocalModItem = (MyLocalModItem)sender.Tag;
		DeleteMods(new LocalResourceFile[1] { myLocalModItem.Entry });
	}

	public void ED_Click(MyIconButton sender, EventArgs e)
	{
		MyLocalModItem myLocalModItem = (MyLocalModItem)sender.Tag;
		EDMods(new LocalResourceFile[1] { myLocalModItem.Entry }, !myLocalModItem.Entry.IsEnabled);
	}

	public void SearchRun()
	{
		if (IsSearching)
		{
			List<ModBase.SearchEntry<LocalResourceFile>> list = new List<ModBase.SearchEntry<LocalResourceFile>>();
			foreach (LocalResourceFile item in LocalResourceLoaders.LocalResourceLoader.Output ?? Enumerable.Empty<LocalResourceFile>())
			{
				List<ModBase.SearchSource> list2 = new List<ModBase.SearchSource>();
				list2.Add(new ModBase.SearchSource(item.Display));
				list2.Add(new ModBase.SearchSource(item.File.Name));
				if (item.Version != null)
				{
					list2.Add(new ModBase.SearchSource(item.Version, 0.2));
				}
				if (item.Description != null && Operators.CompareString(item.Description, "", TextCompare: false) != 0)
				{
					list2.Add(new ModBase.SearchSource(item.Description, 0.4));
				}
				if ((object)item.Project != null)
				{
					if (Operators.CompareString(item.Project.RawName, item.Display, TextCompare: false) != 0)
					{
						list2.Add(new ModBase.SearchSource(item.Project.RawName));
					}
					if (Operators.CompareString(item.Project.TranslatedName, item.Project.RawName, TextCompare: false) != 0)
					{
						list2.Add(new ModBase.SearchSource(item.Project.TranslatedName));
					}
					if (Operators.CompareString(item.Project.Description, item.Description, TextCompare: false) != 0)
					{
						list2.Add(new ModBase.SearchSource(item.Project.Description, 0.4));
					}
					list2.Add(new ModBase.SearchSource(string.Join("", item.Project.Tags), 0.2));
				}
				list.Add(new ModBase.SearchEntry<LocalResourceFile>
				{
					Item = item,
					SearchSource = list2
				});
			}
			SearchResult = (from r in ModBase.Search(list, SearchBox.Text, 6, 0.35)
				select r.Item).ToList();
		}
		RefreshUI();
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (SearchBox != null)
		{
			KeyEventHandler value2 = SearchBox_PreviewKeyDown;
			MySearchBox.TextChangedEventHandler obj = (object a0, EventArgs a1) =>
			{
				SearchRun();
			};
			SearchBox.PreviewKeyDown += value2;
			SearchBox.TextChanged += obj;
		}
		if (BtnManageOpen != null)
		{
			MyButton.ClickEventHandler obj = BtnManageOpen_Click;
			BtnManageOpen.Click += obj;
		}
		if (BtnManageInstall != null)
		{
			MyButton.ClickEventHandler obj = BtnManageInstall_Click;
			BtnManageInstall.Click += obj;
		}
		if (BtnManageDownload != null)
		{
			MyButton.ClickEventHandler obj = BtnManageDownload_Click;
			BtnManageDownload.Click += obj;
		}
		if (BtnManageSelectAll != null)
		{
			MyButton.ClickEventHandler obj = BtnManageSelectAll_Click;
			BtnManageSelectAll.Click += obj;
		}
		if (BtnFilterAll != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				ChangeFilter((MyRadioButton)a0, a1);
			};
			BtnFilterAll.Check += obj;
		}
		if (BtnFilterEnabled != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				ChangeFilter((MyRadioButton)a0, a1);
			};
			BtnFilterEnabled.Check += obj;
		}
		if (BtnFilterDisabled != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				ChangeFilter((MyRadioButton)a0, a1);
			};
			BtnFilterDisabled.Check += obj;
		}
		if (BtnFilterCanUpdate != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				ChangeFilter((MyRadioButton)a0, a1);
			};
			BtnFilterCanUpdate.Check += obj;
		}
		if (BtnHintDownload != null)
		{
			MyButton.ClickEventHandler obj = BtnManageDownload_Click;
			BtnHintDownload.Click += obj;
		}
		if (BtnHintInstall != null)
		{
			MyButton.ClickEventHandler obj = BtnManageInstall_Click;
			BtnHintInstall.Click += obj;
		}
		if (BtnHintOpen != null)
		{
			MyButton.ClickEventHandler obj = BtnManageOpen_Click;
			BtnHintOpen.Click += obj;
		}
		if (Load != null)
		{
			MyLoading.ClickEventHandler obj = Load_Click;
			Load.Click += obj;
			MyLoading.StateChangedEventHandler obj2 = (object a0, MyLoading.MyLoadingState a1, MyLoading.MyLoadingState a2) =>
			{
				UnselectedAllWithAnimation();
			};
			Load.StateChanged += obj2;;
		}
		if (BtnSelectUpdate != null)
		{
			MyIconTextButton.ClickEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				BtnSelectUpdate_Click();
			};
			BtnSelectUpdate.Click += obj;
		}
		if (BtnSelectEnable != null)
		{
			MyIconTextButton.ClickEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				BtnSelectED_Click((MyIconTextButton)a0, a1);
			};
			BtnSelectEnable.Click += obj;
		}
		if (BtnSelectDisable != null)
		{
			MyIconTextButton.ClickEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				BtnSelectED_Click((MyIconTextButton)a0, a1);
			};
			BtnSelectDisable.Click += obj;
		}
		if (BtnSelectDelete != null)
		{
			MyIconTextButton.ClickEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				BtnSelectDelete_Click();
			};
			BtnSelectDelete.Click += obj;
		}
		if (BtnSelectCancel != null)
		{
			MyIconTextButton.ClickEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				BtnSelectCancel_Click();
			};
			BtnSelectCancel.Click += obj;
		}
	}
}
