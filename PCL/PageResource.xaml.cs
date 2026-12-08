using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;
using PCLCS;

namespace PCL;

[ContentProperty("SearchTags")]
[DesignerGenerated]
public partial class PageResource : MyScrollViewer, IComponentConnector
{
	private string _TypeName;

	private string _TypeNameSpaced;

	private ResourceTypes _Type;

	public static ModMinecraft.McInstance TargetInstance = null;

	public static string TargetName = null;

	public ModLoader.LoaderTask<ResourceSearcher.SearchRequest, int> Loader;

	public ResourceSearcher.SearchResult Storage;

	public const int PAGE_SIZE = 40;

	public int Page;

	// 2.14：搜索卡淡入是否已经启动（每次进页重置，避免 SizeChanged 与兜底定时器重复启动）
	private bool _0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded;

	private StaticLocalInitFlag _0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init;

	public ItemCollection SearchTags => ComboSearchTag.Items;

	public string TypeName
	{
		get
		{
			return _TypeName;
		}
		set
		{
			if (Operators.CompareString(_TypeName, value, TextCompare: false) != 0)
			{
				_TypeName = value;
				Loader.Name = $"社区资源获取：{value}";
			}
		}
	}

	public string TypeNameSpaced
	{
		get
		{
			return _TypeNameSpaced;
		}
		set
		{
			if (Operators.CompareString(_TypeNameSpaced, value, TextCompare: false) != 0)
			{
				_TypeNameSpaced = value;
				PanAlways.Title = $"搜索{value}";
				Load.Text = $"正在获取{value}列表";
			}
		}
	}

	public ResourceTypes PageType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _Type;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			if (_Type != value)
			{
				_Type = value;
				BtnSearchInstallModPack.Visibility = (((int)value != 2) ? Visibility.Collapsed : Visibility.Visible);
			}
		}
	}

	public PageResource()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Loaded += PageResource_Loaded;
		_TypeName = "";
		_TypeNameSpaced = "";
		_Type = (ResourceTypes)(-1);
		Loader = ResourceSearcher.GetLoader(LoaderInput);
		Storage = new ResourceSearcher.SearchResult();
		Page = 0;
		InitializeComponent();
		WireEvents();
	}

	private void PageResource_Loaded(object sender, EventArgs e)
	{
		if (_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init == null)
		{
			Interlocked.CompareExchange(ref _0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init, new StaticLocalInitFlag(), null);
		}
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init, ref lockTaken);
			if (_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init.State == 0)
			{
				_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init.State = 2;
				_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded = false;
			}
			else if (_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded_0024Init);
			}
		}
		if ((object)TargetInstance != null)
		{
			ResetFilter();
			TextSearchVersion.Text = TargetInstance.Version.VanillaName;
			VB_0024AnonymousDelegate_12<string, MyComboBoxItem> obj = (string Name) =>
			{
				foreach (MyComboBoxItem item in (IEnumerable)ComboSearchLoader.Items)
				{
					if (Operators.ConditionalCompareObjectEqual(item.Content, Name, TextCompare: false))
					{
						return item;
					}
				}
				return (MyComboBoxItem)ComboSearchLoader.Items[0];
			};
			if (TargetInstance.Version.HasForge)
			{
				ComboSearchLoader.SelectedItem = obj("Forge");
			}
			else if (TargetInstance.Version.HasFabric)
			{
				ComboSearchLoader.SelectedItem = obj("Fabric");
			}
			else if (TargetInstance.Version.HasNeoForge)
			{
				ComboSearchLoader.SelectedItem = obj("NeoForge");
			}
			TargetInstance = null;
			if (TargetName != null)
			{
				TextSearchName.Text = TargetName;
				TargetName = null;
			}
			if (_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded)
			{
				StartNewSearch();
			}
			ScrollToHome();
		}
		if (_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded)
		{
			return;
		}
		_0024STATIC_0024PageResource_Loaded_002420211C1281D_0024IsFirstLoaded = true;
		MyPageRight ownerPage = (MyPageRight)Parent;
		ownerPage.PageLoaderInit(Load, PanLoad, PanContent, PanAlways, Loader, (ModLoader.LoaderTask<ResourceSearcher.SearchRequest, int> a0) =>
		{
			Load_OnFinish();
		}, LoaderInput);
		// 2.14：直接订阅加载器自身的状态（MyLoading 的 StateChanged 在部分路径上不会触发），
		// 失败时立刻清空列表并给出提示，避免显示上一次搜索的旧结果、或者一直停在加载卡上。
		Loader.OnStateChangedUi += delegate(ModLoader.LoaderBase loaderBase, ModBase.LoadState newState, ModBase.LoadState oldState)
		{
			if (newState != ModBase.LoadState.Failed)
			{
				return;
			}
			string failText = ((Loader.Error != null) ? Loader.Error.Message : null);
			PanProjects.Children.Clear();
			CardPages.Visibility = Visibility.Collapsed;
			CardProjects.Visibility = Visibility.Collapsed;
			HintError.Visibility = Visibility.Visible;
			if (failText != null && (failText.Contains("没有搜索结果") || failText.Contains("没有符合条件的结果")))
			{
				HintError.Text = "没有找到符合条件的结果，试试更换关键词或筛选条件。";
			}
			else
			{
				HintError.Text = ((!string.IsNullOrEmpty(failText)) ? ("获取失败：" + failText) : "获取失败，请稍后再试。");
			}
			ResetLater();
		};
		if (Loader.State == ModBase.LoadState.Finished || Loader.State == ModBase.LoadState.Failed)
		{
			ResetLater();
		}

	}

	private ResourceSearcher.SearchRequest LoaderInput()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			ResourceSearcher.SearchRequest searchRequest = new ResourceSearcher.SearchRequest(PageType, Storage, (Page + 1) * 40);
			string gameVersion;
			if (Operators.CompareString(TextSearchVersion.Text, "全部 (也可自行输入)", TextCompare: false) != 0)
			{
				gameVersion = ((TextSearchVersion.Text.Contains(".") || TextSearchVersion.Text.Contains("w")) ? TextSearchVersion.Text : null);
			}
			else
			{
				gameVersion = null;
			}
			searchRequest.SearchText = TextSearchName.Text;
			searchRequest.GameVersion = gameVersion;
			searchRequest.Tag = Conversions.ToString(NewLateBinding.LateGet(ComboSearchTag.SelectedItem, null, "Tag", new object[0], null, null, null));
			searchRequest.ModLoaders = (ModLoaders)(int)Math.Round((unchecked((int)PageType) == 1) ? ModBase.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ComboSearchLoader.SelectedItem, null, "Tag", new object[0], null, null, null))) : 0.0);
			searchRequest.Sources = (ResourcePlatforms)(int)Math.Round(ModBase.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(ComboSearchSource.SelectedItem, null, "Tag", new object[0], null, null, null))));
			return searchRequest;
		}
	}

	private void Load_OnFinish()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		checked
		{
			try
			{
				Logger.Info($"开始可视化{TypeNameSpaced}列表，已储藏 {Storage.Results.Count} 个结果，当前在第 {Page + 1} 页", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageDownload\\Resource\\PageResource.xaml.vb");
				CardProjects.Visibility = Visibility.Visible;
				PanProjects.Children.Clear();
				// 2.14：没有结果时不能继续走后面的 GetRange（Count-1 = -1 会抛异常，异常被吞掉后页面就是一片空白）
				if (Storage.Results.Count == 0)
				{
					CardPages.Visibility = Visibility.Collapsed;
					CardProjects.Visibility = Visibility.Collapsed;
					LabPage.Text = "1";
					BtnPageFirst.IsEnabled = false;
					BtnPageFirst.Opacity = 0.2;
					BtnPageLeft.IsEnabled = false;
					BtnPageLeft.Opacity = 0.2;
					BtnPageRight.IsEnabled = false;
					BtnPageRight.Opacity = 0.2;
					HintError.Visibility = Visibility.Visible;
					HintError.Text = ((Storage.ErrorMessage != null) ? Storage.ErrorMessage : "没有找到符合条件的结果，试试更换关键词或筛选条件。");
					ResetLater();
					ScrollToTop();
					return;
				}
				int num = Math.Min(Page * 40, Storage.Results.Count - 1);
				// 2.14：原来一次性创建 40 个资源条目（每个都是复杂控件树 + 图标），会把 UI 线程卡住一两百毫秒，
				// 期间加载动画看着就是「卡住」的。这里改成每帧创建一小批，加载动画/滚动都保持流畅。
				List<ResourceProject> batchItems = Storage.Results.GetRange(num, Math.Min(Storage.Results.Count - num, 40));
				bool showGameVersion = Loader.Input.GameVersion == null;
				bool showLoader = unchecked((int)Loader.Input.ModLoaders == 0 && ((int)PageType == 1 || (int)PageType == 2));
				int batchIndex = 0;
				System.Action addBatch = null;
				addBatch = delegate
				{
					try
					{
						int created = 0;
						while (batchIndex < batchItems.Count && created < 6)
						{
							PanProjects.Children.Add(batchItems[batchIndex].ToResourceItem(showGameVersion, showLoader));
							batchIndex++;
							created++;
						}
						if (batchIndex < batchItems.Count)
						{
							System.Windows.Application.Current.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Render, addBatch);
						}
					}
					catch (Exception exBatch)
					{
						Logger.Warn(exBatch, $"分批创建{TypeNameSpaced}列表条目失败", (LogBehavior)1, "PageResource");
					}
				};
				addBatch();
				CardPages.Visibility = ((Storage.Results.Count <= 40 && Storage.CurseForgeOffset >= Storage.CurseForgeTotal && Storage.ModrinthOffset >= Storage.ModrinthTotal) ? Visibility.Collapsed : Visibility.Visible);
				LabPage.Text = Conversions.ToString(Page + 1);
				BtnPageFirst.IsEnabled = Page > 1;
				BtnPageFirst.Opacity = ((Page > 1) ? 1.0 : 0.2);
				BtnPageLeft.IsEnabled = Page > 0;
				BtnPageLeft.Opacity = ((Page > 0) ? 1.0 : 0.2);
				bool flag = Storage.Results.Count > 40 * (Page + 1) || Storage.CurseForgeOffset < Storage.CurseForgeTotal || Storage.ModrinthOffset < Storage.ModrinthTotal;
				BtnPageRight.IsEnabled = flag;
				BtnPageRight.Opacity = (flag ? 1.0 : 0.2);
				if (Storage.ErrorMessage == null)
				{
					HintError.Visibility = Visibility.Collapsed;
					HintError.Text = string.Empty;   // 2.14：收起时一并清空文案，避免残留上一次的失败信息
				}
				else
				{
					HintError.Visibility = Visibility.Visible;
					HintError.Text = Storage.ErrorMessage;
				}
				// 2.14 兜底：结果就绪就直接显示内容区，不再依赖 loader 状态机的动画切换
				ResetLater();
				ScrollToTop();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, $"可视化{TypeNameSpaced}列表出错", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageDownload\\Resource\\PageResource.xaml.vb");
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ResetLater(int Round = 0)
	{
		ModAnimation.AniStart(ModAnimation.AaCode(delegate
		{
			MyPageRight page = Parent as MyPageRight;
			if (page != null)
			{
				// 状态机还在播「加载卡进出场」时不要插手，等它播完（最多等 2.4 秒）
				MyPageRight.PageStates state = page.PageState;
				if (state == MyPageRight.PageStates.Empty || state == MyPageRight.PageStates.PageExit)
				{
					return;
				}
				if ((state == MyPageRight.PageStates.LoaderWait || state == MyPageRight.PageStates.LoaderEnter || state == MyPageRight.PageStates.LoaderStay || state == MyPageRight.PageStates.LoaderStayForce || state == MyPageRight.PageStates.LoaderExit) && Round < 6)
				{
					ResetLater(Round + 1);
					return;
				}
			}
			if ((Loader.State == ModBase.LoadState.Finished || Loader.State == ModBase.LoadState.Failed) && (PanContent.Visibility != Visibility.Visible || PanContent.Opacity < 0.9))
			{
				PanContent.Visibility = Visibility.Visible;
				PanContent.Opacity = 1.0;
				PanLoad.Visibility = Visibility.Collapsed;
				PanLoad.Height = double.NaN;
				Logger.Info("[资源过渡] 复检：内容区被状态机收起，已强制恢复", (LogBehavior)0, "PageResource");
			}
		}, 400, After: true), "PageResource Reassert " + Conversions.ToString(ModBase.GetUuid()));
	}

	// 2.14 诊断：把本页关键元素的绝对坐标 + 视觉树上每一级的 Margin / RenderTransform 全部打出来，定位累积位移
	private void Load_State(object sender, MyLoading.MyLoadingState state, MyLoading.MyLoadingState oldState)
	{
		// 2.14：三块面板的显隐与动画全部交给页面状态机（和「原版游戏」一致），这里只保留 json 损坏时的自动重试
		if (Loader.State != ModBase.LoadState.Failed)
		{
			return;
		}
		string text = "";
		if (Loader.Error != null)
		{
			text = Loader.Error.Message;
		}
		// 2.14：搜索失败（例如筛选组合没有结果）时给出提示并把内容区恢复出来，
		// 否则页面会一直停在加载卡上（「正在获取 Mod 列表 - 0%」）。
		PanProjects.Children.Clear();
		CardPages.Visibility = Visibility.Collapsed;
		CardProjects.Visibility = Visibility.Collapsed;
		HintError.Visibility = Visibility.Visible;
		if (text != null && (text.Contains("没有搜索结果") || text.Contains("没有符合条件的结果")))
		{
			HintError.Text = "没有找到符合条件的结果，试试更换关键词或筛选条件。";
		}
		else
		{
			HintError.Text = ((text.Length > 0) ? ("获取失败：" + text) : "获取失败，请稍后再试。");
		}
		ResetLater();
		if (text.Contains("不是有效的 json 文件"))
		{
			Logger.Warn($"下载的{TypeNameSpaced}列表 json 文件损坏，已自动重试", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageDownload\\Resource\\PageResource.xaml.vb");
			((MyPageRight)Parent).PageLoaderRestart();
		}
	}

	private void BtnPageFirst_Click(object sender, RoutedEventArgs e)
	{
		ChangePage(0);
	}

	private void BtnPageLeft_Click(object sender, RoutedEventArgs e)
	{
		ChangePage(checked(Page - 1));
	}

	private void BtnPageRight_Click(object sender, RoutedEventArgs e)
	{
		ChangePage(checked(Page + 1));
	}

	private void ChangePage(int NewPage)
	{
		CardPages.IsEnabled = false;
		Page = NewPage;
		ModMain.FrmMain.BackToTop();
		Logger.Info($"{TypeName}：切换到第 {checked(Page + 1)} 页", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageDownload\\Resource\\PageResource.xaml.vb");
		ModBase.RunInThread(() =>
		{
			Thread.Sleep(100);
			ModBase.RunInUi(() =>
			{
				CardPages.IsEnabled = true;
			});
			Loader.Start();
		});
	}

	private void StartNewSearch()
	{
		Page = 0;
		ModLoader.LoaderTask<ResourceSearcher.SearchRequest, int> loader = Loader;
		ResourceSearcher.SearchRequest Input = LoaderInput();
		if (loader.ShouldStart(ref Input))
		{
			Storage = new ResourceSearcher.SearchResult();
		}
		Loader.Start();
	}

	private void EnterTrigger(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			StartNewSearch();
		}
	}

	private void ResetFilter()
	{
		TextSearchName.Text = "";
		TextSearchVersion.Text = "全部 (也可自行输入)";
		TextSearchVersion.SelectedIndex = 0;
		ComboSearchSource.SelectedIndex = 0;
		ComboSearchTag.SelectedIndex = 0;
		ComboSearchLoader.SelectedIndex = 0;
		Loader.LastFinishedTime = 0L;
	}

	private void TextSearchVersion_TextChanged()
	{
		if (!TextSearchVersion.IsDropDownOpen)
		{
			UpdateSearchLoaderVisibility();
		}
	}

	private void UpdateSearchLoaderVisibility()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)PageType == 1 && (TextSearchVersion.Text.Contains(".") || TextSearchVersion.Text.Contains("w")))
		{
			ComboSearchLoader.Visibility = Visibility.Visible;
			Grid.SetColumnSpan(TextSearchVersion, 1);
		}
		else
		{
			ComboSearchLoader.Visibility = Visibility.Collapsed;
			Grid.SetColumnSpan(TextSearchVersion, 2);
			ComboSearchLoader.SelectedIndex = 0;
		}
	}

	private void BtnSearchInstallModPack_Click(object sender, EventArgs e)
	{
		ModModpack.ModpackInstall();
	}

	private void WireEvents()
	{
		if (TextSearchName != null)
		{
			KeyEventHandler value2 = EnterTrigger;
			TextSearchName.KeyDown += value2;
		}
		if (TextSearchVersion != null)
		{
			KeyEventHandler value2 = EnterTrigger;
			MyComboBox.TextChangedEventHandler obj = (object a0, TextChangedEventArgs a1) =>
			{
				TextSearchVersion_TextChanged();
			};
			EventHandler value3 = (object a0, EventArgs a1) =>
			{
				UpdateSearchLoaderVisibility();
			};
			TextSearchVersion.KeyDown += value2;
			TextSearchVersion.TextChanged += obj;
			TextSearchVersion.DropDownClosed += value3;
		}
		if (BtnSearchRun != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				StartNewSearch();
			};
			BtnSearchRun.Click += obj;
		}
		if (BtnSearchReset != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				ResetFilter();
			};
			BtnSearchReset.Click += obj;
		}
		if (BtnSearchInstallModPack != null)
		{
			MyButton.ClickEventHandler obj = BtnSearchInstallModPack_Click;
			BtnSearchInstallModPack.Click += obj;
		}
		if (BtnPageFirst != null)
		{
			MyIconButton.ClickEventHandler obj = (object a0, EventArgs a1) =>
			{
				BtnPageFirst_Click(RuntimeHelpers.GetObjectValue(a0), (RoutedEventArgs)a1);
			};
			BtnPageFirst.Click += obj;
		}
		if (BtnPageLeft != null)
		{
			MyIconButton.ClickEventHandler obj = (object a0, EventArgs a1) =>
			{
				BtnPageLeft_Click(RuntimeHelpers.GetObjectValue(a0), (RoutedEventArgs)a1);
			};
			BtnPageLeft.Click += obj;
		}
		if (BtnPageRight != null)
		{
			MyIconButton.ClickEventHandler obj = (object a0, EventArgs a1) =>
			{
				BtnPageRight_Click(RuntimeHelpers.GetObjectValue(a0), (RoutedEventArgs)a1);
			};
			BtnPageRight.Click += obj;
		}
		if (Load != null)
		{
			MyLoading.StateChangedEventHandler obj = Load_State;
			Load.StateChanged += obj;
		}
	}
}
