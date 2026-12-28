using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using CrystalNyaCore.Wpf.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PCL.My;

namespace PCL;

[DesignerGenerated]
public partial class FormMain : Window, IComponentConnector
{
	public enum PageType
	{
		Launch,
		Download,
		Setup,
		Other,
		InstanceSelect,
		TaskManager,
		InstanceSetup,
		ResourceDetail,
		HelpDetail
	}

	public enum PageSubType
	{
		Default = 0,
		DownloadInstall = Default,
		DownloadMod = 2,
		DownloadPack = 3,
		DownloadDataPack = 4,
		DownloadResourcePack = 5,
		DownloadShader = 6,
		SetupLaunch = Default,
		SetupLink = 1,
		SetupUI = DownloadMod,
		SetupSystem = DownloadPack,
		SetupModPresets = 7,
		SetupAccounts = 8,

		OtherAbout = SetupLink,
		OtherTest = DownloadMod,
		InstanceOverall = Default,
		InstanceSetup = SetupLink,
		InstanceMod = DownloadMod,
		InstanceModDisabled = DownloadPack,
		InstanceExport = DownloadDataPack
	}

	public class PageStackData
	{
		public PageType Page;

		public object Additional;

		public override bool Equals(object other)
		{
			if (other == null)
			{
				return false;
			}
			if (other is PageStackData)
			{
				PageStackData pageStackData = (PageStackData)other;
				if (Page != pageStackData.Page)
				{
					return false;
				}
				if (Additional == null)
				{
					return pageStackData.Additional == null;
				}
				return pageStackData.Additional != null && Additional.Equals(RuntimeHelpers.GetObjectValue(pageStackData.Additional));
			}
			if (other is int)
			{
				if (Operators.ConditionalCompareObjectNotEqual(Page, other, TextCompare: false))
				{
					return false;
				}
				return Additional == null;
			}
			return false;
		}

		public static bool operator ==(PageStackData left, PageStackData right)
		{
			return EqualityComparer<PageStackData>.Default.Equals(left, right);
		}

		public static bool operator !=(PageStackData left, PageStackData right)
		{
			return !(left == right);
		}

		public static implicit operator PageStackData(PageType Value)
		{
			return new PageStackData
			{
				Page = Value
			};
		}

		public static implicit operator PageType(PageStackData Value)
		{
			return Value.Page;
		}
	}

	internal sealed class _Closure_0024__25_002D0
	{
		public IEnumerable<string> _0024VB_0024Local_FilePathList;

		public _Closure_0024__25_002D0(_Closure_0024__25_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_FilePathList = arg0._0024VB_0024Local_FilePathList;
			}
		}

		internal void _Lambda_0024__0()
		{
			_Closure_0024__25_002D1 arg = default;
			_Closure_0024__25_002D1 CS_0024_003C_003E8__locals4 = default(_Closure_0024__25_002D1);
			CS_0024_003C_003E8__locals4 = new _Closure_0024__25_002D1(arg);
			string text = _0024VB_0024Local_FilePathList.First();
			Logger.Warn(string.Format("接受文件拖拽：{0}{1}", text, _0024VB_0024Local_FilePathList.Any() ? $" 等 {_0024VB_0024Local_FilePathList.Count()} 个文件" : ""), (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			if (DirectoryUtils.Exists(_0024VB_0024Local_FilePathList.First()) && !FileUtils.Exists(_0024VB_0024Local_FilePathList.First()))
			{
				ModMain.Hint("请拖入一个文件，而非文件夹！", ModMain.HintType.Red);
				return;
			}
			if (!FileUtils.Exists(_0024VB_0024Local_FilePathList.First()))
			{
				ModMain.Hint("拖入的文件不存在：" + _0024VB_0024Local_FilePathList.First(), ModMain.HintType.Red);
				return;
			}
			List<string> list = _0024VB_0024Local_FilePathList.ToList();
			if (_0024VB_0024Local_FilePathList.Count() > 1)
			{
				foreach (string item in list)
				{
					if (!new string[4] { "jar", "litemod", "disabled", "old" }.Contains(StringExtensions.Lower(StringExtensions.AfterLast(item, ".", false))))
					{
						ModMain.Hint("一次请只拖入一个文件！", ModMain.HintType.Red);
						return;
					}
				}
			}
			CS_0024_003C_003E8__locals4._0024VB_0024Local_Extension = StringExtensions.Lower(StringExtensions.AfterLast(text, ".", false));
			if (Operators.CompareString(CS_0024_003C_003E8__locals4._0024VB_0024Local_Extension, "xaml", TextCompare: false) == 0)
			{
				Logger.Info("文件后缀为 XAML，作为主页加载", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				if (!FileUtils.Exists(Paths.Base + "PCL\\Custom.xaml") || ModMain.MyMsgBox("已存在一个主页文件，是否要将它覆盖？", "覆盖确认", "覆盖", "取消") != 2)
				{
					FileUtils.Copy(text, Paths.Base + "PCL\\Custom.xaml");
					ModBase.RunInUi(() =>
					{
						Settings.Set("UiCustomType", 1);
						ModMain.FrmLaunchRight.ForceRefresh();
						ModMain.Hint("已加载主页自定义文件！", ModMain.HintType.Green);
					});
				}
			}
			else
			{
				if (PageInstanceMod.InstallMods(list))
				{
					return;
				}
				if (new string[3] { "zip", "rar", "mrpack" }.Any((string t) => Operators.CompareString(t, CS_0024_003C_003E8__locals4._0024VB_0024Local_Extension, TextCompare: false) == 0))
				{
					Logger.Info("文件为压缩包，尝试作为整合包安装", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
					try
					{
						ModModpack.ModpackInstall(text);
						ModBase.RunInUi(() =>
						{
							ModMain.FrmMain.PageChange(PageType.TaskManager);
						});
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						if (ExceptionExtensions.IsCanceled(ex2))
						{
							ProjectData.ClearProjectError();
							return;
						}
						ProjectData.ClearProjectError();
					}
				}
				if (Operators.CompareString(CS_0024_003C_003E8__locals4._0024VB_0024Local_Extension, "rar", TextCompare: false) == 0)
				{
					ModMain.Hint("PCL 无法处理 rar 格式的压缩包，请在解压后重新压缩为 zip 格式再试！");
					return;
				}
				try
				{
					Logger.Info("尝试进行错误报告分析", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
					CrashAnalyzer crashAnalyzer = new CrashAnalyzer();
					crashAnalyzer.Import(text);
					if (crashAnalyzer.Prepare())
					{
						crashAnalyzer.Analyze();
						crashAnalyzer.Output(IsManualAnalyze: true, new List<string>());
						return;
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					Logger.Error(ex4, "自主错误报告分析失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
					ProjectData.ClearProjectError();
				}
				ModMain.Hint("PCL 无法确定应当执行的文件拖拽操作……");
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__25_002D1
	{
		public string _0024VB_0024Local_Extension;

		public _Closure_0024__25_002D1(_Closure_0024__25_002D1 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Extension = arg0._0024VB_0024Local_Extension;
			}
		}

		internal bool _Lambda_0024__2(string t)
		{
			return Operators.CompareString(t, _0024VB_0024Local_Extension, TextCompare: false) == 0;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__9_002D0
	{
		public ScaleTransform _0024VB_0024Local_TransformScale;

		public TranslateTransform _0024VB_0024Local_TransformPos;

		public RotateTransform _0024VB_0024Local_TransformRotate;

		public _Closure_0024__9_002D0(_Closure_0024__9_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_TransformScale = arg0._0024VB_0024Local_TransformScale;
				_0024VB_0024Local_TransformPos = arg0._0024VB_0024Local_TransformPos;
				_0024VB_0024Local_TransformRotate = arg0._0024VB_0024Local_TransformRotate;
			}
		}

		internal void _Lambda_0024__2(object i)
		{
			ScaleTransform scaleTransform;
			(scaleTransform = _0024VB_0024Local_TransformScale).ScaleX = Conversions.ToDouble(Operators.AddObject(scaleTransform.ScaleX, i));
			(scaleTransform = _0024VB_0024Local_TransformScale).ScaleY = Conversions.ToDouble(Operators.AddObject(scaleTransform.ScaleY, i));
		}

		internal void _Lambda_0024__3(object i)
		{
			TranslateTransform translateTransform;
			(translateTransform = _0024VB_0024Local_TransformPos).Y = Conversions.ToDouble(Operators.AddObject(translateTransform.Y, i));
		}

		internal void _Lambda_0024__4(object i)
		{
			RotateTransform rotateTransform;
			(rotateTransform = _0024VB_0024Local_TransformRotate).Angle = Conversions.ToDouble(Operators.AddObject(rotateTransform.Angle, i));
		}
	}

	private bool IsWindowLoadFinished;

	private static bool IsLogShown = false;

	public bool IsSizeSaveable;

	public bool IsSystemTimeChanged;

	private bool _Hidden;

	public PageStackData PageCurrent;

	public PageStackData PageLast;

	public List<PageStackData> PageStack;

	public MyPageLeft PageLeft;

	public MyPageRight PageRight;

	private bool IsChangingPage;

	public MouseEventArgs lastMouseArg;

	private DragHelper _0024STATIC_0024_002Ector_00242001_0024Helper;

	private StaticLocalInitFlag _0024STATIC_0024_002Ector_00242001_0024Helper_0024Init;

	private IDataObject _0024STATIC_0024HandleDrag_002420211C1284AD_0024PrevData;

	private DragDropEffects _0024STATIC_0024HandleDrag_002420211C1284AD_0024PrevEffects;

	public bool Hidden
	{
		get
		{
			return _Hidden;
		}
		set
		{
			if (_Hidden == value)
			{
				return;
			}
			_Hidden = value;
			if (value)
			{
				Left -= 10000.0;
				ShowInTaskbar = false;
				Visibility = Visibility.Hidden;
				Logger.Info($"窗口已隐藏，位置：({Left},{Top})", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			}
			else
			{
				if (Left < -2000.0)
				{
					Left += 10000.0;
				}
				ShowWindowToTop();
			}
		}
	}

	public PageSubType PageCurrentSub
	{
		get
		{
			PageStackData pageCurrent = PageCurrent;
			if (pageCurrent == PageType.Download)
			{
				if (ModMain.FrmDownloadLeft == null)
				{
					ModMain.FrmDownloadLeft = new PageDownloadLeft();
				}
				return ModMain.FrmDownloadLeft.PageID;
			}
			if (pageCurrent == PageType.Setup)
			{
				if (ModMain.FrmSetupLeft == null)
				{
					ModMain.FrmSetupLeft = new PageSetupLeft();
				}
				return ModMain.FrmSetupLeft.PageID;
			}
			if (pageCurrent == PageType.Other)
			{
				if (ModMain.FrmOtherLeft == null)
				{
					ModMain.FrmOtherLeft = new PageOtherLeft();
				}
				return ModMain.FrmOtherLeft.PageID;
			}
			if (pageCurrent == PageType.InstanceSetup)
			{
				if (ModMain.FrmInstanceLeft == null)
				{
					ModMain.FrmInstanceLeft = new PageInstanceLeft();
				}
				return ModMain.FrmInstanceLeft.PageID;
			}
			return PageSubType.Default;
		}
	}

	public FormMain()
	{
		Loaded += FormMain_Loaded;
		Closing += FormMain_Closing;
		SizeChanged += (object a0, SizeChangedEventArgs a1) =>
		{
			FormMain_SizeChanged();
		};
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			FormMain_SizeChanged();
		};
		KeyDown += FormMain_KeyDown;
		MouseDown += FormMain_MouseDown;
		Activated += (object a0, EventArgs a1) =>
		{
			FormMain_Activated();
		};
		Drop += FrmMain_Drop;
		MouseMove += FormMain_MouseMove;
		IsWindowLoadFinished = false;
		IsSizeSaveable = false;
		IsSystemTimeChanged = false;
		_Hidden = false;
		PageCurrent = PageType.Launch;
		PageLast = PageType.Launch;
		PageStack = new List<PageStackData>();
		IsChangingPage = false;
		lastMouseArg = null;
		ModBase.ApplicationStartTick = ModBase.GetTimeMs();
		ModMain.FrmMain = this;
		ModMain.FrmLaunchLeft = new PageLaunchLeft();
		ModMain.FrmLaunchRight = new PageLaunchRight();
		int num = Settings.Get<int>("SystemLastVersionReg");
		if (num < ModBase.VersionCode)
		{
			UpgradeSub(num);
		}
		else if (num > ModBase.VersionCode)
		{
			DowngradeSub(num);
		}
		if (!Settings.HasSaved("LaunchArgumentIndieV2"))
		{
			if (Settings.HasSaved("LaunchArgumentIndie"))
			{
				Logger.Info("从老 PCL 迁移版本隔离", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				Settings.Set("LaunchArgumentIndieV2", Settings.Get<int>("LaunchArgumentIndie"));
			}
			else if (ModBase.HasIniKey("Setup", "LaunchVersionSelect"))
			{
				Logger.Info("从老 PCL 升级，但此前未调整版本隔离，使用老的版本隔离默认值", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				Settings.Set("LaunchArgumentIndieV2", Settings.GetDefault("LaunchArgumentIndie"));
			}
			else
			{
				Logger.Info("全新的 PCL，使用新的版本隔离默认值", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				Settings.Set("LaunchArgumentIndieV2", Settings.GetDefault("LaunchArgumentIndieV2"));
			}
		}
		Settings.Set("UiLauncherTheme", 14);   // 2.14：只剩自定义主题，固定为 14（由滑块控制配色）
		ModSecret.ThemeRefresh(14);
		AddHandler(DragDrop.DragEnterEvent, new DragEventHandler(HandleDrag), handledEventsToo: true);
		AddHandler(DragDrop.DragOverEvent, new DragEventHandler(HandleDrag), handledEventsToo: true);
		InitializeComponent();
		WireEvents();
		Opacity = 0.0;
		if (WindowsUtils.HasAdminRole())
		{
			if (_0024STATIC_0024_002Ector_00242001_0024Helper_0024Init == null)
			{
				Interlocked.CompareExchange(ref _0024STATIC_0024_002Ector_00242001_0024Helper_0024Init, new StaticLocalInitFlag(), null);
			}
			bool lockTaken = false;
			try
			{
				Monitor.Enter(_0024STATIC_0024_002Ector_00242001_0024Helper_0024Init, ref lockTaken);
				if (_0024STATIC_0024_002Ector_00242001_0024Helper_0024Init.State == 0)
				{
					_0024STATIC_0024_002Ector_00242001_0024Helper_0024Init.State = 2;
					_0024STATIC_0024_002Ector_00242001_0024Helper = new DragHelper();
				}
				else if (_0024STATIC_0024_002Ector_00242001_0024Helper_0024Init.State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				_0024STATIC_0024_002Ector_00242001_0024Helper_0024Init.State = 1;
				if (lockTaken)
				{
					Monitor.Exit(_0024STATIC_0024_002Ector_00242001_0024Helper_0024Init);
				}
			}
			SourceInitialized += (object a0, EventArgs a1) =>
			{
				_Lambda_0024__3_002D0();
			};
			Closing += (object a0, CancelEventArgs a1) =>
			{
				_Lambda_0024__3_002D1();
			};
			_0024STATIC_0024_002Ector_00242001_0024Helper.DragDrop += (object a0, EventArgs a1) =>
			{
				_Lambda_0024__3_002D2();
			};
		}
		if (!Information.IsNothing(ModMain.FrmLaunchLeft.Parent))
		{
			ModMain.FrmLaunchLeft.SetValue(ContentPresenter.ContentProperty, null);
		}
		if (!Information.IsNothing(ModMain.FrmLaunchRight.Parent))
		{
			ModMain.FrmLaunchRight.SetValue(ContentPresenter.ContentProperty, null);
		}
		PanMainLeft.Child = ModMain.FrmLaunchLeft;
		PageLeft = ModMain.FrmLaunchLeft;
		PanMainRight.DisplayedPageChanged += BtnExtraBack.ShowRefresh;
		PanMainRight.SetInitialPage(ModMain.FrmLaunchRight);
		PageRight = ModMain.FrmLaunchRight;
		ModMain.FrmLaunchRight.PageState = MyPageRight.PageStates.ContentStay;
		if (ModBase.ModeDebug)
		{
			ModMain.Hint("[调试模式] PCL 正以调试模式运行，这可能会导致性能下降，若无必要请不要开启！");
		}
		ModMinecraft.McFolderListLoader.Start(0);
		Logger.Info($"第二阶段加载用时：{checked(ModBase.GetTimeMs() - ModBase.ApplicationStartTick)} ms", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
	}

	private void FormMain_Loaded(object sender, RoutedEventArgs e)
	{
		ModBase.ApplicationStartTick = ModBase.GetTimeMs();
		ModBase.Handle = new WindowInteropHelper(this).Handle;
		UpdateBackgroundAndTitleBar();
		PageSetupUI.HiddenRefresh();
		PageSetupUI.BackgroundRefresh(IsHint: false, Refresh: true);
		ModMusic.MusicRefreshPlay(ShowHint: false, IsFirstLoad: true);
		BtnExtraDownload.ShowCheck = BtnExtraDownload_ShowCheck;
		BtnExtraBack.ShowCheck = BtnExtraBack_ShowCheck;
		BtnExtraApril.ShowCheck = BtnExtraApril_ShowCheck;
		BtnExtraShutdown.ShowCheck = BtnExtraShutdown_ShowCheck;
		BtnExtraApril.ShowRefresh();
		MyResizer myResizer = new MyResizer(this);
		myResizer.addResizerDown(ResizerB);
		myResizer.addResizerLeft(ResizerL);
		myResizer.addResizerLeftDown(ResizerLB);
		myResizer.addResizerLeftUp(ResizerLT);
		myResizer.addResizerRight(ResizerR);
		myResizer.addResizerRightDown(ResizerRB);
		myResizer.addResizerRightUp(ResizerRT);
		myResizer.addResizerUp(ResizerT);
		ModSecret.ThemeRefreshMain();
		try
		{
			Height = Settings.Get<int>("WindowHeight");
			Width = Settings.Get<int>("WindowWidth");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "读取窗口默认大小失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			Height = MinHeight + 100.0;
			Width = MinWidth + 100.0;
			ProjectData.ClearProjectError();
		}
		Topmost = false;
		checked
		{
			if (ModMain.FrmStart != null)
			{
				ModMain.FrmStart.Close(new TimeSpan(0, 0, 0, 0, (int)Math.Round(400.0 / ModAnimation.AniSpeed)));
			}
			Top = (ModBase.GetWPFSize(MyWpfExtension.Computer.Screen.WorkingArea.Height) - Height) / 2.0;
			Left = (ModBase.GetWPFSize(MyWpfExtension.Computer.Screen.WorkingArea.Width) - Width) / 2.0;
			IsSizeSaveable = true;
			ShowWindowToTop();
			((HwndSource)PresentationSource.FromVisual(this)).AddHook(WndProc);
			StateChanged += delegate
			{
				if (WindowState != WindowState.Minimized)
				{
					RestoreFromMinimize();
				}
			};
			// 2.14：先把首次布局跑完再启动弹出动画。
			// 否则「整窗首次布局/绘制」的那一两百毫秒会被算进动画里，表现出来就是开启动画一顿。
			try
			{
				UpdateLayout();
			}
			catch (Exception exLayout)
			{
				Logger.Warn(exLayout, "启动前预布局失败", (LogBehavior)0, "FormMain");
			}
			// 2.14 特性：启动动画期间给背景套动画缓存，模糊背景只光栅化一次，动画每帧只做合成
			StartFormShowAnimationDeferred();
			ModAnimation.AniStart();
			ModMain.TimerMainStart();
			_ = MigrateSavedAccountsAsync();
			ModBase.RunInNewThread(() =>
			{
				try
				{
					ModJava.JavaInit();
					Thread.Sleep(100);
					ModDownload.DlClientListMojangLoader.Start(1);
					RunCountSub();
					ModBase.RunInNewThread(ModMain.TryClearTaskTemp, "TryClearTaskTemp", ThreadPriority.BelowNormal);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					Logger.Error(ex4, "初始化加载池运行失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
					ProjectData.ClearProjectError();
				}
			}, "初始化", ThreadPriority.Lowest);
			Logger.Info($"第三阶段加载用时：{ModBase.GetTimeMs() - ModBase.ApplicationStartTick} ms", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
	}

	private async System.Threading.Tasks.Task MigrateSavedAccountsAsync()
	{
		if (await AccountSessions.MigrateLegacyAsync() && !ModBase.IsProgramEnding)
			ModMain.FrmLaunchLeft?.RefreshSavedSessions();
	}

	private void RunCountSub()
	{
		Settings.Set("SystemCount", checked(Settings.Get<int>("SystemCount") + 1));
	}

	private void UpgradeSub(int LastVersionCode)
	{
		Logger.Info($"版本号从 {LastVersionCode} 升高到 {ModBase.VersionCode}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		Settings.Set("SystemLastVersionReg", ModBase.VersionCode);
		int num = Settings.Get<int>("SystemHighestBetaVersionReg");
		if (num < ModBase.VersionCode)
		{
			Settings.Set("SystemHighestBetaVersionReg", ModBase.VersionCode);
			Logger.Info($"最高版本号从 {num} 升高到 {ModBase.VersionCode}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
		if (Settings.Get<int>("LaunchArgumentWindowType") == 5)
		{
			Settings.Set("LaunchArgumentWindowType", 1);
		}
		if (LastVersionCode <= 161 && FileUtils.Exists(Paths.Base + "PCL\\CustomSkin.png") && !FileUtils.Exists(Paths.AppDataThenName + "CustomSkin.png"))
		{
			FileUtils.Copy(Paths.Base + "PCL\\CustomSkin.png", Paths.AppDataThenName + "CustomSkin.png");
			Logger.Info("已移动离线自定义皮肤 (162)", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
		if (LastVersionCode <= 263 && FileUtils.Exists(ModBase.PathTemp + "CustomSkin.png") && !FileUtils.Exists(Paths.AppDataThenName + "CustomSkin.png"))
		{
			FileUtils.Copy(ModBase.PathTemp + "CustomSkin.png", Paths.AppDataThenName + "CustomSkin.png");
			Logger.Info("已移动离线自定义皮肤 (264)", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
		if (Settings.HasSaved("ToolDownloadTranslate") && !Settings.HasSaved("ToolDownloadTranslateV2"))
		{
			Settings.Set("ToolDownloadTranslateV2", checked(Settings.Get<int>("ToolDownloadTranslate") + 1));
			Logger.Info("已从老版本迁移 Mod 命名设置", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
		if (LastVersionCode <= 381 && Settings.HasSaved("LaunchAdvanceJvm") && Operators.CompareString(Settings.Get<string>("LaunchAdvanceJvm").ToString().Replace("-XX:+UseG1GC ", "")
			.Replace("-XX:-UseAdaptiveSizePolicy ", "")
			.Trim(), Settings.GetDefault("LaunchAdvanceJvm"), TextCompare: false) == 0)
		{
			Settings.Reset("LaunchAdvanceJvm");
			Logger.Info("已重置 JVM 参数设置", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
	}

	private void DowngradeSub(int LastVersionCode)
	{
		Logger.Info($"版本号从 {LastVersionCode} 降低到 {ModBase.VersionCode}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		Settings.Set("SystemLastVersionReg", ModBase.VersionCode);
	}

	private void FormMain_Closing(object sender, CancelEventArgs e)
	{
		EndProgram(SendWarning: true);
		e.Cancel = true;
	}

	public void EndProgram(bool SendWarning)
	{
		if (ModNet.HasDownloadingTask())
		{
			if (SendWarning && ModMain.MyMsgBox("还有下载任务尚未完成，是否确定退出？", "提示", "确定", "取消") == 2)
			{
				return;
			}
			ModBase.RunInNewThread(() =>
			{
				Logger.Info("正在强行停止任务", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				foreach (ModLoader.LoaderBase item in ((IEnumerable<ModLoader.LoaderBase>)ModLoader.LoaderTaskbar).ToList())
				{
					item.Cancel();
				}
			}, "强行停止下载任务");
		}
		ModBase.RunInUiWait(() =>
		{
			IsHitTestVisible = false;
			if (PanBack.RenderTransform == null)
			{
				_Closure_0024__9_002D0 arg = default;
				_Closure_0024__9_002D0 CS_0024_003C_003E8__locals13 = default(_Closure_0024__9_002D0);
				CS_0024_003C_003E8__locals13 = new _Closure_0024__9_002D0(arg);
				CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformPos = new TranslateTransform(0.0, 0.0);
				CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformRotate = new RotateTransform(0.0);
				CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformScale = new ScaleTransform(1.0, 1.0);
				PanBack.RenderTransform = new TransformGroup
				{
					Children = new TransformCollection(new Transform[3] { CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformRotate, CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformPos, CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformScale })
				};
				ModAnimation.AniStart(new ModAnimation.AniData[6]
				{
					ModAnimation.AaOpacity(this, 0.0 - Opacity, 140, 40, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Weak)),
					ModAnimation.AaDouble((object i) =>
					{
						ScaleTransform scaleTransform;
						(scaleTransform = CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformScale).ScaleX = Conversions.ToDouble(Operators.AddObject(scaleTransform.ScaleX, i));
						(scaleTransform = CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformScale).ScaleY = Conversions.ToDouble(Operators.AddObject(scaleTransform.ScaleY, i));
					}, 0.88 - CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformScale.ScaleX, 180),
					ModAnimation.AaDouble((object i) =>
					{
						TranslateTransform translateTransform;
						(translateTransform = CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformPos).Y = Conversions.ToDouble(Operators.AddObject(translateTransform.Y, i));
					}, 20.0 - CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformPos.Y, 180, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Weak)),
					ModAnimation.AaDouble((object i) =>
					{
						RotateTransform rotateTransform;
						(rotateTransform = CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformRotate).Angle = Conversions.ToDouble(Operators.AddObject(rotateTransform.Angle, i));
					}, 0.6 - CS_0024_003C_003E8__locals13._0024VB_0024Local_TransformRotate.Angle, 180, 0, new ModAnimation.AniEaseInoutFluent(ModAnimation.AniEasePower.Weak)),
					ModAnimation.AaCode(() =>
					{
						IsHitTestVisible = false;
						Top = -10000.0;
						ShowInTaskbar = false;
					}, 210),
					ModAnimation.AaCode(() =>
					{
						EndProgramForce();
					}, 230)
				}, "Form Close");
			}
			else
			{
				EndProgramForce();
			}
			Logger.Info("收到关闭指令", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		});
	}

	public static void EndProgramForce(ModBase.ProcessReturnValues ReturnCode = ModBase.ProcessReturnValues.Success)
	{
		int try0000_dispatch = -1;
		checked
		{
			int num3 = default;
			int num = default;
			int num2 = default;
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0000_dispatch)
					{
					default:
						ProjectData.ClearProjectError();
						num3 = 1;
						goto IL_0007;
					case 314:
						{
							num = num2;
							switch (num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0000;
							}
							int num4 = unchecked(num + 1);
							num = 0;
							switch (num4)
							{
							case 1:
								break;
							case 2:
								goto IL_0007;
							case 3:
								goto IL_000f;
							case 4:
								goto IL_001d;
							case 5:
								goto IL_002e;
							case 6:
								goto IL_002e;
							case 7:
								goto IL_0034;
							case 8:
								goto IL_003d;
							case 9:
								goto IL_0044;
							case 10:
								goto IL_0057;
							case 11:
								goto IL_0060;
							case 12:
								goto IL_007d;
							case 13:
								goto IL_008a;
							case 14:
								goto IL_00a8;
							case 15:
								goto IL_00b0;
							case 16:
								goto IL_00bd;
							case 17:
								goto IL_00c3;
							case 18:
								goto end_IL_0000_2;
							default:
								goto end_IL_0000;
							case 19:
								goto end_IL_0000_3;
							}
							goto default;
						}
						IL_00c3:
						num2 = 17;
						Environment.Exit(unchecked((int)ReturnCode));
						break;
						IL_0007:
						num2 = 2;
						ModBase.IsProgramEnding = true;
						goto IL_000f;
						IL_000f:
						num2 = 3;
						ModAnimation.AniControlEnabled++;
						goto IL_001d;
						IL_001d:
						num2 = 4;						goto IL_00						;						IL_00						:						num2 = 5;						goto IL_002e;						IL_002e:
						num2 = 6;
						if (ReturnCode == ModBase.ProcessReturnValues.Exception)
						{
							goto IL_0034;
						}
						goto IL_008a;
						IL_0034:
						num2 = 7;
						if (!IsLogShown)
						{
							goto IL_003d;
						}
						goto IL_007d;
						IL_003d:
						num2 = 8;
						ModMain.FeedbackInfo();
						goto IL_0044;
						IL_0044:
						num2 = 9;
						Logger.Info("已打开日志文件夹，其中的 Log1~5.txt 包含错误信息。", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
						goto IL_0057;
						IL_0057:
						num2 = 10;
						IsLogShown = true;
						goto IL_0060;
						IL_0060:
						num2 = 11;
						ModBase.StartProcess(Paths.Base + "PCL\\Log1.txt");
						goto IL_007d;
						IL_007d:
						num2 = 12;
						Thread.Sleep(500);
						goto IL_008a;
						IL_008a:
						num2 = 13;
						Logger.Info($"程序已退出，返回值：{ReturnCode}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
						goto IL_00a8;
						IL_00a8:
						num2 = 14;
						ConfigUtils.SaveAll();
						goto IL_00b0;
						IL_00b0:
						num2 = 15;
						Logger.Instance.Flush();
						goto IL_00bd;
						IL_00bd:
						num2 = 16;
						if (ReturnCode == ModBase.ProcessReturnValues.Success)
						{
							break;
						}
						goto IL_00c3;
						end_IL_0000_2:
						break;
					}
					num2 = 18;
					Process.GetCurrentProcess().Kill();
					break;
					end_IL_0000:;
				}
				catch (Exception ex) when ((num3 != 0) & (num == 0))
				{
					ProjectData.SetProjectError(ex);
					try0000_dispatch = 314;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				end_IL_0000_3:
				break;
			}
			if (num != 0)
			{
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BtnTitleClose_Click(object sender, RoutedEventArgs e)
	{
		EndProgram(SendWarning: true);
	}

	private void FormDragMove(object sender, MouseButtonEventArgs e)
	{
		int try0000_dispatch = -1;
		int num3 = default;
		int num = default;
		int num2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0000_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = 1;
					goto IL_0007;
				case 79:
					{
						num = num2;
						switch (num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0000;
						}
						int num4 = num + 1;
						num = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0007;
						case 3:
							goto end_IL_0000_2;
						default:
							goto end_IL_0000;
						case 4:
							goto end_IL_0000_3;
						}
						goto default;
					}
					IL_0007:
					num2 = 2;
					if (!Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "IsMouseDirectlyOver", new object[0], null, null, null)))
					{
						goto end_IL_0000_3;
					}
					break;
					end_IL_0000_2:
					break;
				}
				num2 = 3;
				DragMove();
				break;
				end_IL_0000:;
			}
			catch (Exception ex) when ((num3 != 0) & (num == 0))
			{
				ProjectData.SetProjectError(ex);
				try0000_dispatch = 79;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			end_IL_0000_3:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void FormMain_SizeChanged()
	{
		if (IsSizeSaveable)
		{
			Settings.Set("WindowHeight", Height);
			Settings.Set("WindowWidth", Width);
		}
		RectForm.Rect = new Rect(0.0, 0.0, BorderForm.ActualWidth, BorderForm.ActualHeight);
		PanForm.Width = BorderForm.ActualWidth + 0.001;
		PanForm.Height = BorderForm.ActualHeight + 0.001;
		PanMain.Width = PanForm.Width;
		PanMain.Height = Math.Max(0.0, PanForm.Height - PanTitle.ActualHeight);
		if (WindowState == WindowState.Maximized)
		{
			WindowState = WindowState.Normal;
		}
	}

	private void BtnTitleMin_Click()
	{
		MinimizeWithAnimation();
	}

	// 2.14：AllowsTransparency 的窗口不会走 Windows 自带的最小化动画（DWM 对分层窗口不生成动画），
	// 这里自己做一段「向底部收缩 + 淡出」的动画，再真正最小化；恢复时反向播放。
	private void MinimizeWithAnimation()
	{
		if (WindowState == WindowState.Minimized || IsMinimizeAnimating)
		{
			return;
		}
		IsMinimizeAnimating = true;
		if (!(PanBack.RenderTransform is ScaleTransform))
		{
			PanBack.RenderTransform = new ScaleTransform(1.0, 1.0);
			PanBack.RenderTransformOrigin = new Point(0.5, 1.0);
		}
		ModAnimation.AniCacheBegin(PanBack);
		ModAnimation.AniStart(new ModAnimation.AniData[3]
		{
			ModAnimation.AaScaleTransform(PanBack, 0.86 - ((ScaleTransform)PanBack.RenderTransform).ScaleX, 150, 0, new ModAnimation.AniEaseInFluent(ModAnimation.AniEasePower.Middle)),
			ModAnimation.AaOpacity(this, 0.0 - Opacity, 140, 0, new ModAnimation.AniEaseInFluent(ModAnimation.AniEasePower.Weak)),
			ModAnimation.AaCode(() =>
			{
				WindowState = WindowState.Minimized;
			}, 0, After: true)
		}, "FrmMain Minimize", RefreshTime: true);
	}

	private void RestoreFromMinimize()
	{
		if (!IsMinimizeAnimating && Opacity > 0.05)
		{
			return;
		}
		IsMinimizeAnimating = false;
		double targetOpacity = (double)Settings.Get<int>("UiLauncherTransparent") / 1000.0 + 0.4;
		ModAnimation.AniStart(new ModAnimation.AniData[3]
		{
			ModAnimation.AaOpacity(this, targetOpacity - Opacity, 160, 0, ModAnimation.EaseOutWeak),
			ModAnimation.AaScaleTransform(PanBack, 1.0 - (((PanBack.RenderTransform is ScaleTransform) ? ((ScaleTransform)PanBack.RenderTransform).ScaleX : 1.0)), 170, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Middle)),
			ModAnimation.AaCode(() =>
			{
				PanBack.RenderTransform = null;
				ModAnimation.AniCacheEnd(PanBack);
			}, 0, After: true)
		}, "FrmMain Restore", RefreshTime: true);
	}

	private bool IsMinimizeAnimating;

	public static void UpdateBackgroundAndTitleBar(object Value)
	{
		if (ModMain.FrmMain != null && ModMain.FrmMain.IsLoaded)
		{
			ModMain.FrmMain.UpdateBackgroundAndTitleBar();
		}
	}

	public void UpdateBackgroundAndTitleBar()
	{
		Logger.Info("从设置更新背景图片与标题栏样式", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		ImgBack.Opacity = (double)Settings.Get<int>("UiBackgroundOpacity") / 1000.0;
		double num = checked(Settings.Get<int>("UiBackgroundBlur") + 1);
		if (num == 1.0)
		{
			ImgBack.Effect = null;
		}
		else
		{
			ImgBack.Effect = new BlurEffect
			{
				Radius = num
			};
		}
		ImgBack.Margin = new Thickness((0.0 - num) / 1.8);
		int num2 = Settings.Get<int>("UiBackgroundSuit");
		if (ImgBack.Background != null)
		{
			ImageBrush imageBrush = (ImageBrush)ImgBack.Background;
			if (num2 == 0)
			{
				num2 = ((!(imageBrush.ImageSource.Width < PanMain.ActualWidth / 2.0) || !(imageBrush.ImageSource.Height < PanMain.ActualHeight / 2.0)) ? 2 : 4);
			}
			imageBrush.Stretch = Stretch.UniformToFill;
			imageBrush.TileMode = TileMode.None;
			imageBrush.Viewport = new Rect(0.0, 0.0, 1.0, 1.0);
			imageBrush.ViewportUnits = BrushMappingMode.RelativeToBoundingBox;
			imageBrush.AlignmentX = AlignmentX.Center;
			imageBrush.AlignmentY = AlignmentY.Center;
			switch (num2)
			{
			case 1:
				imageBrush.Stretch = Stretch.None;
				break;
			case 3:
				imageBrush.Stretch = Stretch.Fill;
				break;
			case 4:
				imageBrush.Stretch = Stretch.None;
				imageBrush.TileMode = TileMode.Tile;
				imageBrush.Viewport = new Rect(0.0, 0.0, imageBrush.ImageSource.Width, imageBrush.ImageSource.Height);
				imageBrush.ViewportUnits = BrushMappingMode.Absolute;
				break;
			case 5:
				imageBrush.AlignmentX = AlignmentX.Left;
				imageBrush.AlignmentY = AlignmentY.Top;
				break;
			case 6:
				imageBrush.AlignmentX = AlignmentX.Right;
				imageBrush.AlignmentY = AlignmentY.Top;
				break;
			case 7:
				imageBrush.AlignmentX = AlignmentX.Left;
				imageBrush.AlignmentY = AlignmentY.Bottom;
				break;
			case 8:
				imageBrush.AlignmentX = AlignmentX.Right;
				imageBrush.AlignmentY = AlignmentY.Bottom;
				break;
			case 9:
				imageBrush.AlignmentX = AlignmentX.Left;
				imageBrush.AlignmentY = AlignmentY.Center;
				break;
			case 10:
				imageBrush.AlignmentX = AlignmentX.Right;
				imageBrush.AlignmentY = AlignmentY.Center;
				break;
			case 11:
				imageBrush.AlignmentX = AlignmentX.Center;
				imageBrush.AlignmentY = AlignmentY.Top;
				break;
			case 12:
				imageBrush.AlignmentX = AlignmentX.Center;
				imageBrush.AlignmentY = AlignmentY.Bottom;
				break;
			}
		}
		switch (Settings.Get<int>("UiLogoType"))
		{
		case 0:
			ShapeTitleLogo.Visibility = Visibility.Collapsed;
			LabTitleLogo.Visibility = Visibility.Collapsed;
			ImageTitleLogo.Visibility = Visibility.Collapsed;
			if (!Information.IsNothing(ModMain.FrmSetupUI))
			{
				ModMain.FrmSetupUI.CheckLogoLeft.Visibility = Visibility.Visible;
				ModMain.FrmSetupUI.PanLogoText.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanLogoChange.Visibility = Visibility.Collapsed;
			}
			break;
		case 1:
			ShapeTitleLogo.Visibility = Visibility.Visible;
			LabTitleLogo.Visibility = Visibility.Collapsed;
			ImageTitleLogo.Visibility = Visibility.Collapsed;
			if (!Information.IsNothing(ModMain.FrmSetupUI))
			{
				ModMain.FrmSetupUI.CheckLogoLeft.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanLogoText.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanLogoChange.Visibility = Visibility.Collapsed;
			}
			break;
		case 2:
			ShapeTitleLogo.Visibility = Visibility.Collapsed;
			LabTitleLogo.Visibility = Visibility.Visible;
			ImageTitleLogo.Visibility = Visibility.Collapsed;
			if (!Information.IsNothing(ModMain.FrmSetupUI))
			{
				ModMain.FrmSetupUI.CheckLogoLeft.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanLogoText.Visibility = Visibility.Visible;
				ModMain.FrmSetupUI.PanLogoChange.Visibility = Visibility.Collapsed;
			}
			break;
		case 3:
			ShapeTitleLogo.Visibility = Visibility.Collapsed;
			LabTitleLogo.Visibility = Visibility.Collapsed;
			ImageTitleLogo.Visibility = Visibility.Visible;
			if (!Information.IsNothing(ModMain.FrmSetupUI))
			{
				ModMain.FrmSetupUI.CheckLogoLeft.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanLogoText.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanLogoChange.Visibility = Visibility.Visible;
			}
			try
			{
				ImageTitleLogo.Source = Paths.Base + "PCL\\Logo.png";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ImageTitleLogo.Source = null;
				Logger.Error(ex2, "显示标题栏图片失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				ProjectData.ClearProjectError();
			}
			break;
		}
		ModMain.FrmSetupUI?.CardLogo.TriggerForceResize();
		LabTitleLogo.Text = Settings.Get<string>("UiLogoText");
		PanTitleMain.ColumnDefinitions[0].Width = new GridLength((!Settings.Get<bool>("UiLogoLeft") || Settings.Get<int>("UiLogoType") != 0) ? 1 : 0, GridUnitType.Star);
	}

	private void FormMain_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.IsRepeat)
		{
			return;
		}
		if (e.SystemKey == Key.LeftAlt || e.SystemKey == Key.RightAlt)
		{
			e.Handled = true;
		}
		if (WpfExtensions.Any(PanMsg.Children))
		{
			if (e.Key == Key.Return)
			{
				NewLateBinding.LateCall(PanMsg.Children[0], null, "Btn1_Click", new object[0], null, null, null, IgnoreReturn: true);
			}
			else if (e.Key == Key.Escape || (e.Key == Key.W && Keyboard.Modifiers.HasFlag(ModifierKeys.Control)))
			{
				object obj = PanMsg.Children[0];
				if (!(obj is MyMsgInput) && !(obj is MyMsgSelect) && Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Btn3", new object[0], null, null, null), null, "Visibility", new object[0], null, null, null), Visibility.Visible, TextCompare: false))
				{
					NewLateBinding.LateCall(obj, null, "Btn3_Click", new object[0], null, null, null, IgnoreReturn: true);
				}
				else if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Btn2", new object[0], null, null, null), null, "Visibility", new object[0], null, null, null), Visibility.Visible, TextCompare: false))
				{
					NewLateBinding.LateCall(obj, null, "Btn2_Click", new object[0], null, null, null, IgnoreReturn: true);
				}
				else
				{
					NewLateBinding.LateCall(obj, null, "Btn1_Click", new object[0], null, null, null, IgnoreReturn: true);
				}
			}
			return;
		}
		if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
		{
			MySearchBox search = PageRight switch
			{
				PageInstanceMod mods => mods.SearchBox,
				PageSetupModPresets presets => presets.SearchMods,
				PageSetupAccounts accounts => accounts.SearchAccounts,
				_ => null
			};
			if (search is { IsVisible: true, IsEnabled: true })
			{
				search.BringIntoView();
				search.TextBox.Focus();
				search.TextBox.SelectAll();
				e.Handled = true;
			}
			return;
		}
		if (e.Key == Key.Escape)
		{
			if (PageCurrent != PageType.Launch || ModMain.FrmLaunchLeft == null || !ModMain.FrmLaunchLeft.TryCancelByEsc())
			{
				TriggerPageBack();
			}
		}
		if (e.Key == Key.F11 && PageCurrent == PageType.InstanceSelect)
		{
			ModMain.FrmSelectRight.ShowHidden = !ModMain.FrmSelectRight.ShowHidden;
			ModLoader.LoaderFolderRun(ModMinecraft.McInstanceListLoader, ModMinecraft.McFolderSelected, ModLoader.LoaderFolderRunType.ForceRun, 1, "versions\\");
		}
		else if (e.Key == Key.F12)
		{
			PageSetupUI.HiddenForceShow = !PageSetupUI.HiddenForceShow;
			if (PageSetupUI.HiddenForceShow)
			{
				ModMain.Hint("功能隐藏设置已暂时关闭！", ModMain.HintType.Green);
			}
			else
			{
				ModMain.Hint("功能隐藏设置已重新开启！", ModMain.HintType.Green);
			}
			PageSetupUI.HiddenRefresh();
		}
		else if (e.Key == Key.F5)
		{
			// 部分侧栏也会转发刷新请求给右页，每次只分派一次。
			var refreshable = PageRight as IRefreshable ?? PageLeft as IRefreshable;
			refreshable?.Refresh();
			e.Handled = refreshable != null;
		}
		else if (e.Key == Key.W && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
		{
			EndProgram(SendWarning: true);
		}
		else if (e.Key == Key.Return && PageCurrent == PageType.Launch)
		{
			if (ModMain.IsAprilEnabled && !ModMain.IsAprilGiveup)
			{
				ModMain.Hint("木大！");
			}
			else
			{
				ModMain.FrmLaunchLeft.LaunchButtonClick();
			}
		}
	}

	private void FormMain_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (ModMain.FrmMain.PanMsg.Children.Count <= 0 && !ModMain.WaitingMyMsgBox.Any() && (e.ChangedButton == MouseButton.XButton1 || e.ChangedButton == MouseButton.XButton2))
		{
			TriggerPageBack();
		}
	}

	private void TriggerPageBack()
	{
		if (PageCurrent == PageType.Download && PageCurrentSub == PageSubType.Default && ModMain.FrmDownloadInstall.IsInSelectPage)
		{
			ModMain.FrmDownloadInstall.ExitSelectPage();
		}
		else
		{
			PageBack();
		}
	}

	private void FormMain_Activated()
	{
		try
		{
			if (PageCurrent == PageType.InstanceSetup && PageCurrentSub == PageSubType.DownloadMod)
			{
				ModMain.FrmInstanceMod.ReloadModList();
			}
			else if (PageCurrent == PageType.InstanceSetup && (PageCurrentSub == PageSubType.SetupLink || PageCurrentSub == PageSubType.DownloadDataPack))
			{
				PageInstanceLeft.ReloadCurrentJava();
			}
			else if (PageCurrent == PageType.InstanceSelect)
			{
				ModLoader.LoaderFolderRun(ModMinecraft.McInstanceListLoader, ModMinecraft.McFolderSelected, ModLoader.LoaderFolderRunType.RunOnUpdated, 1, "versions\\");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "切回窗口时出错", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void HandleDrag(object sender, DragEventArgs e)
	{
		try
		{
			if (e.Handled && e.Effects != DragDropEffects.None)
			{
				return;
			}
			e.Handled = true;
			if (e.Data == _0024STATIC_0024HandleDrag_002420211C1284AD_0024PrevData)
			{
				e.Effects = _0024STATIC_0024HandleDrag_002420211C1284AD_0024PrevEffects;
				return;
			}
			e.Effects = DragDropEffects.None;
			if (e.Data.GetDataPresent(DataFormats.Text))
			{
				string text = Conversions.ToString(e.Data.GetData(DataFormats.Text));
				if (StringExtensions.StartsWithF(text, "authlib-injector:yggdrasil-server:", false))
				{
					e.Effects = DragDropEffects.Copy;
				}
				else if (StringExtensions.StartsWithF(text, "file:///", false))
				{
					e.Effects = DragDropEffects.Copy;
				}
			}
			else if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
				if (array != null && array.Length > 0)
				{
					e.Effects = DragDropEffects.Link;
				}
			}
			_0024STATIC_0024HandleDrag_002420211C1284AD_0024PrevData = e.Data;
			_0024STATIC_0024HandleDrag_002420211C1284AD_0024PrevEffects = e.Effects;
			Logger.Info($"设置拖放类型：{e.Effects}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "处理拖放时出错", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void FrmMain_Drop(object sender, DragEventArgs e)
	{
		try
		{
			ShowWindowToTop();
			if (e.Data.GetDataPresent(DataFormats.Text))
			{
				try
				{
					string text = Conversions.ToString(e.Data.GetData(DataFormats.Text));
					Logger.Info($"接受文本拖拽：{text}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
					if (StringExtensions.StartsWithF(text, "authlib-injector:yggdrasil-server:", false))
					{
						e.Handled = true;
						e.Effects = DragDropEffects.Copy;
						string text2 = StringUtils.FormUrlUnescape(text.Substring("authlib-injector:yggdrasil-server:".Length));
						Logger.Info($"Authlib 拖拽：{text2}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
						if (!string.IsNullOrEmpty(new ValidateHttp().Validate(text2)))
						{
							ModMain.Hint($"输入的 Authlib 验证服务器不符合网址格式（{text2}）！", ModMain.HintType.Red);
						}
						else
						{
							ModMinecraft.McInstance mcInstance = ((PageCurrent == PageType.InstanceSetup) ? PageInstanceLeft.Instance : ModMinecraft.McInstanceSelected);
							if ((object)mcInstance == null)
							{
								ModMain.Hint("请先下载游戏，再设置第三方登录！", ModMain.HintType.Red);
							}
							else
							{
								if (Operators.CompareString(text2, "https://littleskin.cn/api/yggdrasil", TextCompare: false) == 0)
								{
									if (ModMain.MyMsgBox($"是否要在版本 {mcInstance.Name} 中开启 LittleSkin 登录？" + "\r\n你可以在 版本设置 → 设置 → 服务器选项 中修改登录方式。", "第三方登录开启确认", "确定", "取消") == 2)
									{
										return;
									}
									Settings.Set("VersionServerLogin", 4, mcInstance);
									Settings.Set("VersionServerAuthServer", "https://littleskin.cn/api/yggdrasil", mcInstance);
									Settings.Set("VersionServerAuthRegister", "https://littleskin.cn/auth/register", mcInstance);
									Settings.Set("VersionServerAuthName", "LittleSkin 登录", mcInstance);
								}
								else
								{
									if (ModMain.MyMsgBox($"是否要在版本 {mcInstance.Name} 中开启第三方登录？" + "\r\n" + $"登录服务器：{text2}" + "\r\n\r\n你可以在 版本设置 → 设置 → 服务器选项 中修改登录方式。", "第三方登录开启确认", "确定", "取消") == 2)
									{
										return;
									}
									Settings.Set("VersionServerLogin", 4, mcInstance);
									Settings.Set("VersionServerAuthServer", text2, mcInstance);
									Settings.Set("VersionServerAuthRegister", text2.Replace("api/yggdrasil", "auth/register"), mcInstance);
									Settings.Set("VersionServerAuthName", "", mcInstance);
								}
								if (PageCurrent == PageType.InstanceSetup && PageCurrentSub == PageSubType.SetupLink)
								{
									ModMain.FrmInstanceSetup.Reload();
								}
								else if (PageCurrent == PageType.Launch)
								{
									ModMain.FrmLaunchLeft.RefreshPage(KeepInput: true, Anim: false);
								}
							}
						}
					}
					else if (StringExtensions.StartsWithF(text, "file:///", false))
					{
						string item = WebUtility.UrlDecode(text).Substring("file:///".Length).Replace("/", "\\");
						e.Handled = true;
						e.Effects = DragDropEffects.Copy;
						FileDrag(new List<string> { item });
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Warn(ex2, "无法接取文本拖拽事件", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
					ProjectData.ClearProjectError();
					return;
				}
			}
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				object objectValue = RuntimeHelpers.GetObjectValue(e.Data.GetData(DataFormats.FileDrop));
				if (objectValue == null)
				{
					ModMain.Hint("请将文件解压后再拖入！", ModMain.HintType.Red);
					return;
				}
				e.Handled = true;
				e.Effects = DragDropEffects.Link;
				FileDrag((IEnumerable<string>)objectValue);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Logger.Error(ex4, "接取拖拽事件失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void FileDrag(IEnumerable<string> FilePathList)
	{
		_Closure_0024__25_002D0 arg = default;
		_Closure_0024__25_002D0 CS_0024_003C_003E8__locals11 = default(_Closure_0024__25_002D0);
		CS_0024_003C_003E8__locals11 = new _Closure_0024__25_002D0(arg);
		CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList = FilePathList;
		ModBase.RunInNewThread(() =>
		{
			_Closure_0024__25_002D1 arg2 = default;
			_Closure_0024__25_002D1 CS_0024_003C_003E8__locals15 = default(_Closure_0024__25_002D1);
			CS_0024_003C_003E8__locals15 = new _Closure_0024__25_002D1(arg2);
			string text = CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.First();
			Logger.Warn(string.Format("接受文件拖拽：{0}{1}", text, CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.Any() ? $" 等 {CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.Count()} 个文件" : ""), (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			if (DirectoryUtils.Exists(CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.First()) && !FileUtils.Exists(CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.First()))
			{
				ModMain.Hint("请拖入一个文件，而非文件夹！", ModMain.HintType.Red);
			}
			else if (!FileUtils.Exists(CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.First()))
			{
				ModMain.Hint("拖入的文件不存在：" + CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.First(), ModMain.HintType.Red);
			}
			else
			{
				List<string> list = CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.ToList();
				if (CS_0024_003C_003E8__locals11._0024VB_0024Local_FilePathList.Count() > 1)
				{
					foreach (string item in list)
					{
						if (!new string[4] { "jar", "litemod", "disabled", "old" }.Contains(StringExtensions.Lower(StringExtensions.AfterLast(item, ".", false))))
						{
							ModMain.Hint("一次请只拖入一个文件！", ModMain.HintType.Red);
							return;
						}
					}
				}
				CS_0024_003C_003E8__locals15._0024VB_0024Local_Extension = StringExtensions.Lower(StringExtensions.AfterLast(text, ".", false));
				if (Operators.CompareString(CS_0024_003C_003E8__locals15._0024VB_0024Local_Extension, "xaml", TextCompare: false) == 0)
				{
					Logger.Info("文件后缀为 XAML，作为主页加载", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
					if (!FileUtils.Exists(Paths.Base + "PCL\\Custom.xaml") || ModMain.MyMsgBox("已存在一个主页文件，是否要将它覆盖？", "覆盖确认", "覆盖", "取消") != 2)
					{
						FileUtils.Copy(text, Paths.Base + "PCL\\Custom.xaml");
						ModBase.RunInUi(() =>
						{
							Settings.Set("UiCustomType", 1);
							ModMain.FrmLaunchRight.ForceRefresh();
							ModMain.Hint("已加载主页自定义文件！", ModMain.HintType.Green);
						});
					}
				}
				else if (!PageInstanceMod.InstallMods(list))
				{
					if (new string[3] { "zip", "rar", "mrpack" }.Any((string t) => Operators.CompareString(t, CS_0024_003C_003E8__locals15._0024VB_0024Local_Extension, TextCompare: false) == 0))
					{
						ModMain.Hint("正在读取压缩包……", ModMain.HintType.Green);
						Logger.Info("文件为压缩包，尝试作为整合包安装", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
						try
						{
							ModModpack.ModpackInstall(text);
							ModBase.RunInUi(() =>
							{
								ModMain.FrmMain.PageChange(PageType.TaskManager);
							});
							return;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							if (ExceptionExtensions.IsCanceled(ex2))
							{
								ProjectData.ClearProjectError();
								return;
							}
							ProjectData.ClearProjectError();
						}
					}
					if (Operators.CompareString(CS_0024_003C_003E8__locals15._0024VB_0024Local_Extension, "rar", TextCompare: false) == 0)
					{
						ModMain.Hint("PCL 无法处理 rar 格式的压缩包，请在解压后重新压缩为 zip 格式再试！");
					}
					else
					{
						try
						{
							Logger.Info("尝试进行错误报告分析", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
							CrashAnalyzer crashAnalyzer = new CrashAnalyzer();
							crashAnalyzer.Import(text);
							if (crashAnalyzer.Prepare())
							{
								crashAnalyzer.Analyze();
								crashAnalyzer.Output(IsManualAnalyze: true, new List<string>());
								return;
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							Logger.Error(ex4, "自主错误报告分析失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
							ProjectData.ClearProjectError();
						}
						ModMain.Hint("PCL 无法确定应当执行的文件拖拽操作……");
					}
				}
			}
		}, "文件拖拽");
	}

	private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		switch (msg)
		{
			case 0x112:
				// 2.14：拦截系统最小化（任务栏右键、Win+D 等），改走自定义最小化动画
				if ((wParam.ToInt32() & 0xFFF0) == 0xF020)
				{
					handled = true;
					MinimizeWithAnimation();
				}
				break;
		case 30:
		{
			DateTime now = DateTime.Now;
			if (DateTime.Compare(now.Date, ModBase.ApplicationOpenTime.Date) == 0)
			{
				Logger.Info($"系统时间微调为：{now.ToLongDateString()} {now.ToLongTimeString()}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				IsSystemTimeChanged = false;
			}
			else
			{
				Logger.Info($"系统时间修改为：{now.ToLongDateString()} {now.ToLongTimeString()}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				IsSystemTimeChanged = true;
			}
			break;
		}
		case 6402:
			Logger.Info($"收到置顶信息：{hwnd.ToInt64()}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			if (!IsWindowLoadFinished)
			{
				Logger.Info("窗口尚未加载完成，忽略置顶请求", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				return IntPtr.Zero;
			}
			ShowWindowToTop();
			handled = true;
			break;
		}
		return IntPtr.Zero;
	}

	public void ShowWindowToTop()
	{
		ModBase.RunInUi(() =>
		{
			Visibility = Visibility.Visible;
			ShowInTaskbar = true;
			WindowState = WindowState.Normal;
			Hidden = false;
			Topmost = true;
			Topmost = false;
			ModMain.SetForegroundWindow(ModBase.Handle);
			Focus();
			Logger.Info($"窗口已置顶，位置：({Left}, {Top}), {Width} x {Height}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		});
	}

	private string PageNameGet(PageStackData Stack)
	{
		return Stack.Page switch
		{
			PageType.InstanceSelect => "版本选择", 
			PageType.TaskManager => "任务管理", 
			PageType.InstanceSetup => "版本设置 - " + (((object)PageInstanceLeft.Instance == null) ? "未知版本" : PageInstanceLeft.Instance.Name), 
			PageType.ResourceDetail => ((ResourceProject)NewLateBinding.LateIndexGet(Stack.Additional, new object[1] { 0 }, null)).TranslatedName, 
			PageType.HelpDetail => ((ModMain.HelpEntry)NewLateBinding.LateIndexGet(Stack.Additional, new object[1] { 0 }, null)).Title, 
			_ => "", 
		};
	}

	private const string DetailTitleAnimation = "FrmMain Titlebar SubLayer";

	public void PageNameRefresh(PageStackData Type)
	{
		ModAnimation.AniStop(DetailTitleAnimation);
		LabTitleInner.Text = PageNameGet(Type);
		LabTitleInner.Opacity = 1;
	}

	private void AnimateDetailTitle(string title)
	{
		ModAnimation.AniStart(new[]
		{
			ModAnimation.AaOpacityTo(LabTitleInner, 0.45, 75),
			ModAnimation.AaCode(() => LabTitleInner.Text = title, After: true),
			ModAnimation.AaOpacityTo(LabTitleInner, 1, 130)
		}, DetailTitleAnimation);
	}

	public void PageNameRefresh()
	{
		PageNameRefresh(PageCurrent);
	}

	// 2.14：左栏子项的 Tag 并不连续，不能再把枚举值当下标用，
	// 否则 PageChange(Setup, SetupSystem) 之类的跨页跳转会抛 ArgumentOutOfRangeException。
	private static void SetLeftItemChecked(System.Windows.Controls.Panel panItem, int tag, PageStackData stack)
	{
		if (panItem == null)
		{
			return;
		}
		foreach (object child in panItem.Children)
		{
			MyListItem item = child as MyListItem;
			if (item == null || item.Tag == null)
			{
				continue;
			}
			int itemTag;
			if (item.Tag is int)
			{
				itemTag = (int)item.Tag;
			}
			else
			{
				itemTag = (int)Math.Round(ModBase.Val(item.Tag));
			}
			if (itemTag == tag)
			{
				item.SetChecked(value: true, user: true, stack == ModMain.FrmMain.PageCurrent);
				return;
			}
		}
	}

	// 2.14：标题栏同理，按 Tag 找对应按钮，避免 PageType 与实际子项数量不一致时越界
	private void SetTitleTabChecked(PageType page)
	{
		if (PanTitleSelect == null)
		{
			return;
		}
		foreach (object child in PanTitleSelect.Children)
		{
			MyRadioButton button = child as MyRadioButton;
			if (button == null || button.Tag == null)
			{
				continue;
			}
			if ((int)Math.Round(ModBase.Val(button.Tag)) == (int)page)
			{
				button.SetChecked(value: true, raiseByMouse: true, Operators.CompareString(PageNameGet(PageCurrent), "", TextCompare: false) == 0);
				return;
			}
		}
	}

	public void PageChange(PageStackData Stack, PageSubType SubType = PageSubType.Default)
	{
		if (Operators.CompareString(PageNameGet(Stack), "", TextCompare: false) == 0)
		{
			PageChangeExit();
			IsChangingPage = true;
			SetTitleTabChecked((PageType)Stack);
			IsChangingPage = false;
			switch (Stack.Page)
			{
			case PageType.Download:
				if (ModMain.FrmDownloadLeft == null)
				{
					ModMain.FrmDownloadLeft = new PageDownloadLeft();
				}
				SetLeftItemChecked(ModMain.FrmDownloadLeft.PanItem, (int)SubType, Stack);
				break;
			case PageType.Setup:
				if (ModMain.FrmSetupLeft == null)
				{
					ModMain.FrmSetupLeft = new PageSetupLeft();
				}
				SetLeftItemChecked(ModMain.FrmSetupLeft.PanItem, (int)SubType, Stack);
				break;
			case PageType.Other:
				if (ModMain.FrmOtherLeft == null)
				{
					ModMain.FrmOtherLeft = new PageOtherLeft();
				}
				SetLeftItemChecked(ModMain.FrmOtherLeft.PanItem, (int)SubType, Stack);
				break;
			}
			PageChangeActual(Stack, SubType);
			return;
		}
		PageType page = Stack.Page;
		if (page == PageType.InstanceSetup)
		{
			if (ModMain.FrmInstanceLeft == null)
			{
				ModMain.FrmInstanceLeft = new PageInstanceLeft();
			}
			SetLeftItemChecked(ModMain.FrmInstanceLeft.PanItem, (int)SubType, Stack);
		}
		PageChangeActual(Stack, SubType);
	}

	private void BtnTitleSelect_Click(MyRadioButton sender, bool raiseByMouse)
	{
		if (!IsChangingPage)
		{
			PageChangeActual((PageType)checked((int)Math.Round(ModBase.Val(RuntimeHelpers.GetObjectValue(sender.Tag)))));
		}
	}

	public void PageBack()
	{
		if (PageStack.Any())
		{
			PageChangeActual(PageStack[0]);
		}
		else
		{
			PageChange(PageType.Launch);
		}
	}

	private void PageChangeActual(PageStackData Stack, PageSubType SubType = (PageSubType)(-1))
	{
		if (PageCurrent == Stack && (PageCurrentSub == SubType || SubType == (PageSubType)(-1)))
		{
			return;
		}
		checked
		{
			ModAnimation.AniControlEnabled++;
			long pageChangeTick = ModBase.GetTimeMs();
			ModAnimation.LastPageChangeTick = ModBase.GetTimeMs() - ModBase.ApplicationStartTick;
			try
			{
				string pageName = PageNameGet(Stack);
				if (string.IsNullOrEmpty(pageName))
				{
					PageChangeExit();
				}
				else if (PageStack.Any())
				{
					AnimateDetailTitle(pageName);
					if (PageStack.Contains(Stack))
					{
						while (PageStack.Contains(Stack))
						{
							PageStack.RemoveAt(0);
						}
					}
					else
					{
						PageStack.Insert(0, PageCurrent);
					}
				}
				else
				{
					PanTitleInner.Visibility = Visibility.Visible;
					PanTitleMain.IsHitTestVisible = false;
					PanTitleInner.IsHitTestVisible = true;
					PageNameRefresh(Stack);
					ModAnimation.AniStart(new ModAnimation.AniData[5]
					{
						ModAnimation.AaOpacity(PanTitleMain, 0.0 - PanTitleMain.Opacity, 150),
						ModAnimation.AaX(PanTitleMain, 12.0 - PanTitleMain.Margin.Left, 150, 0, new ModAnimation.AniEaseInFluent(ModAnimation.AniEasePower.Weak)),
						ModAnimation.AaOpacity(PanTitleInner, 1.0 - PanTitleInner.Opacity, 150, 200),
						ModAnimation.AaX(PanTitleInner, 0.0 - PanTitleInner.Margin.Left, 350, 200, new ModAnimation.AniEaseOutBack()),
						ModAnimation.AaCode(() =>
						{
							PanTitleMain.Visibility = Visibility.Collapsed;
						}, 0, After: true)
					}, "FrmMain Titlebar FirstLayer");
					PageStack.Insert(0, PageCurrent);
				}
				PageLast = PageCurrent;
				PageCurrent = Stack;
				switch (Stack.Page)
				{
				case PageType.Launch:
					PageChangeAnim(ModMain.FrmLaunchLeft, ModMain.FrmLaunchRight);
					break;
				case PageType.Download:
					if (ModMain.FrmDownloadLeft == null)
					{
						ModMain.FrmDownloadLeft = new PageDownloadLeft();
					}
					PageChangeAnim(ModMain.FrmDownloadLeft, (FrameworkElement)ModMain.FrmDownloadLeft.PageGet(SubType));
					break;
				case PageType.Setup:
					if (ModMain.FrmSetupLeft == null)
					{
						ModMain.FrmSetupLeft = new PageSetupLeft();
					}
					PageChangeAnim(ModMain.FrmSetupLeft, (FrameworkElement)ModMain.FrmSetupLeft.PageGet(SubType));
					break;
				case PageType.Other:
					if (ModMain.FrmOtherLeft == null)
					{
						ModMain.FrmOtherLeft = new PageOtherLeft();
					}
					PageChangeAnim(ModMain.FrmOtherLeft, (FrameworkElement)ModMain.FrmOtherLeft.PageGet(SubType));
					break;
				case PageType.InstanceSelect:
					if (ModMain.FrmSelectLeft == null)
					{
						ModMain.FrmSelectLeft = new PageSelectLeft();
					}
					if (ModMain.FrmSelectRight == null)
					{
						ModMain.FrmSelectRight = new PageSelectRight();
					}
					PageChangeAnim(ModMain.FrmSelectLeft, ModMain.FrmSelectRight);
					break;
				case PageType.TaskManager:
					if (ModMain.FrmSpeedLeft == null)
					{
						ModMain.FrmSpeedLeft = new PageSpeedLeft();
					}
					if (ModMain.FrmSpeedRight == null)
					{
						ModMain.FrmSpeedRight = new PageSpeedRight();
					}
					PageChangeAnim(ModMain.FrmSpeedLeft, ModMain.FrmSpeedRight);
					break;
				case PageType.InstanceSetup:
					if (ModMain.FrmInstanceLeft == null)
					{
						ModMain.FrmInstanceLeft = new PageInstanceLeft();
					}
					PageChangeAnim(ModMain.FrmInstanceLeft, (FrameworkElement)ModMain.FrmInstanceLeft.PageGet(SubType));
					break;
				case PageType.ResourceDetail:
					var resourceArguments = (object[])Stack.Additional;
					if (ModMain.FrmDownloadResourceDetail == null)
					{
						ModMain.FrmDownloadResourceDetail = new PageDownloadResourceDetail(resourceArguments);
					}
					else
					{
						ModMain.FrmDownloadResourceDetail.PrepareNavigation(resourceArguments);
					}
					PageChangeAnim(new MyPageLeft(), ModMain.FrmDownloadResourceDetail);
					break;
				case PageType.HelpDetail:
					PageChangeAnim(new MyPageLeft(), (FrameworkElement)NewLateBinding.LateIndexGet(Stack.Additional, new object[1] { 1 }, null));
					break;
				}
				BtnExtraDownload.ShowRefresh();
				BtnExtraApril.ShowRefresh();
				Logger.Info($"[切页总耗时] {ModBase.GetTimeMs() - pageChangeTick}ms", (LogBehavior)0, "FormMain");
				Logger.Info($"切换主要页面：{Stack.Page}, {SubType}，建页耗时 {ModBase.GetTimeMs() - pageChangeTick}ms", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, $"切换主要页面失败（ID {PageCurrent.Page}）", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModAnimation.AniControlEnabled--;
			}
		}
	}

	private long _sidebarNavigation;
	private bool _sidebarSwapPending;

	private void PageChangeAnim(FrameworkElement TargetLeft, FrameworkElement TargetRight)
	{
		var incoming = (MyPageLeft)TargetLeft;
		PageLeft = incoming;
		long request = ++_sidebarNavigation;
		if (!ReferenceEquals(PanMainLeft.Child, incoming))
		{
			_sidebarSwapPending = true;
			PanMainRight.HoldForSidebarChange();
			var outgoing = PanMainLeft.Child as MyPageLeft;
			outgoing?.TriggerHideAnimation();
			ModAnimation.AniStart(ModAnimation.AaCode(() =>
				Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
				{
					if (request == _sidebarNavigation)
					{
						SwapSidebar(incoming, outgoing);
					}
				})), 110), "FrmMain PageChangeLeft");
		}
		else if (_sidebarSwapPending)
		{
			_sidebarSwapPending = false;
			ModAnimation.AniStop("FrmMain PageChangeLeft");
			incoming.TriggerShowAnimation();
			SyncSidebarWidth(PanMainLeft.ActualWidth);
		}
		ChangeRightPage((MyPageRight)TargetRight, reload: PageCurrent.Page == PageType.ResourceDetail, exitTime: 110);
	}

	private void SwapSidebar(MyPageLeft incoming, MyPageLeft outgoing)
	{
		_sidebarSwapPending = false;
		double width = PanMainLeft.ActualWidth;
		try
		{
			if (incoming.Parent is Decorator parent && parent != PanMainLeft)
			{
				parent.Child = null;
			}
			PanMainLeft.Child = incoming;
			outgoing?.FinishTransition();
			PanMainLeft.Background = null;
			incoming.TriggerShowAnimation();

			PanMainLeft.Measure(new Size(double.PositiveInfinity, Math.Max(0, PanMain.ActualHeight)));
			width = PanMainLeft.DesiredSize.Width;
		}
		catch (Exception ex)
		{
			Logger.Warn(ex, "切换页面侧栏失败", (LogBehavior)0, "FormMain");
		}
		finally
		{
			SyncSidebarWidth(width);
		}
	}

	private void SyncSidebarWidth(double width)
	{
		PanMainRight.SetSidebarDestination(PanMain.ActualWidth - width);
		PanMainLeft_Resize(width);
		if (!ModAnimation.AniIsRun("FrmMain LeftChange"))
		{
			PanMainRight.ReleaseSidebarWidth();
		}
	}

	internal void ChangeRightPage(MyPageRight target, bool reload = false, int exitTime = 130)
	{
		PageRight = target;
		PanMainRight.Navigate(target, reload, exitTime);
	}

	private void PageChangeExit()
	{
		if (PageStack.Any())
		{
			ModAnimation.AniStop(DetailTitleAnimation);
			LabTitleInner.Opacity = 1;
			PanTitleMain.Visibility = Visibility.Visible;
			PanTitleMain.IsHitTestVisible = true;
			PanTitleInner.IsHitTestVisible = false;
			ModAnimation.AniStart(new ModAnimation.AniData[5]
			{
				ModAnimation.AaOpacity(PanTitleInner, 0.0 - PanTitleInner.Opacity, 150),
				ModAnimation.AaX(PanTitleInner, -18.0 - PanTitleInner.Margin.Left, 150, 0, new ModAnimation.AniEaseInFluent()),
				ModAnimation.AaOpacity(PanTitleMain, 1.0 - PanTitleMain.Opacity, 150, 200),
				ModAnimation.AaX(PanTitleMain, 0.0 - PanTitleMain.Margin.Left, 350, 200, new ModAnimation.AniEaseOutBack(ModAnimation.AniEasePower.Weak)),
				ModAnimation.AaCode(() =>
				{
					PanTitleInner.Visibility = Visibility.Collapsed;
				}, 0, After: true)
			}, "FrmMain Titlebar FirstLayer");
			PageStack.Clear();
		}
	}

	private void PanMainLeft_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.WidthChanged && ReferenceEquals(PageLeft, PanMainLeft.Child))
		{
			SyncSidebarWidth(e.NewSize.Width);
		}
	}
	// 启动动画结束后在 UI 空闲时逐页准备，避免点击时同步创建页面。
	private void PrepareTabsWhenIdle()
	{
		IEnumerator<Func<FrameworkElement>> pages = TabPagesToPrepare().GetEnumerator();
		DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.ApplicationIdle, Dispatcher)
		{
			Interval = TimeSpan.FromMilliseconds(80)
		};

		void Stop()
		{
			timer.Stop();
			Closed -= OnClosed;
			pages.Dispose();
		}

		void OnClosed(object sender, EventArgs e) => Stop();

		timer.Tick += (_, _) =>
		{
			if (!IsVisible || WindowState == WindowState.Minimized ||
				ModAnimation.AniIsRun("FrmMain PageChangeLeft") ||
				PanMainRight.IsTransitioning ||
				PageLeft?.IsTransitioning == true ||
				(PageRight != null && ModAnimation.AniIsRun("PageRight PageChange " + Conversions.ToString(PageRight.PageUuid))))
			{
				return;
			}

			try
			{
				if (!pages.MoveNext())
				{
					Stop();
					return;
				}

				FrameworkElement page = pages.Current();
				if (page == null || page.IsLoaded || page.Parent != null)
				{
					return;
				}

				double width = page is MyPageLeft ? double.PositiveInfinity : PanMainRight.ActualWidth;
				double height = PanMain.ActualHeight;
				if (width > 0 && height > 0)
				{
					page.Measure(new Size(width, height));
				}
			}
			catch (Exception ex)
			{
				Logger.Warn(ex, "预加载标签页失败", (LogBehavior)0, "FormMain");
			}
		};
		Closed += OnClosed;
		timer.Start();
	}

	private IEnumerable<Func<FrameworkElement>> TabPagesToPrepare()
	{
		yield return () => BtnTitleSelect1.Visibility == Visibility.Visible ? ModMain.FrmDownloadLeft ??= new PageDownloadLeft() : null;
		yield return () => BtnTitleSelect1.Visibility == Visibility.Visible ? (MyPageRight)ModMain.FrmDownloadLeft?.PageGet() : null;
		yield return () => BtnTitleSelect3.Visibility == Visibility.Visible ? ModMain.FrmSetupLeft ??= new PageSetupLeft() : null;
		yield return () => BtnTitleSelect3.Visibility == Visibility.Visible ? (MyPageRight)ModMain.FrmSetupLeft?.PageGet() : null;
		yield return () => BtnTitleSelect4.Visibility == Visibility.Visible ? ModMain.FrmOtherLeft ??= new PageOtherLeft() : null;
		yield return () => BtnTitleSelect4.Visibility == Visibility.Visible ? (MyPageRight)ModMain.FrmOtherLeft?.PageGet() : null;

		foreach (PageSubType subType in new[] { PageSubType.DownloadMod, PageSubType.DownloadPack,
			PageSubType.DownloadDataPack, PageSubType.DownloadResourcePack, PageSubType.DownloadShader })
		{
			yield return () => BtnTitleSelect1.Visibility == Visibility.Visible ? (MyPageRight)ModMain.FrmDownloadLeft?.PageGet(subType) : null;
		}
		yield return () => GetVisibleSubTab(BtnTitleSelect3, "UiHiddenSetupLaunch", () => ModMain.FrmSetupLeft?.PageGet(PageSubType.SetupLaunch));
		yield return () => GetVisibleSubTab(BtnTitleSelect3, "UiHiddenSetupUi", () => ModMain.FrmSetupLeft?.PageGet(PageSubType.SetupUI));
		yield return () => GetVisibleSubTab(BtnTitleSelect3, "UiHiddenSetupSystem", () => ModMain.FrmSetupLeft?.PageGet(PageSubType.SetupSystem));
		yield return () => BtnTitleSelect3.Visibility == Visibility.Visible ? (MyPageRight)ModMain.FrmSetupLeft?.PageGet(PageSubType.SetupModPresets) : null;
		yield return () => BtnTitleSelect3.Visibility == Visibility.Visible ? (MyPageRight)ModMain.FrmSetupLeft?.PageGet(PageSubType.SetupAccounts) : null;
		yield return () => GetVisibleSubTab(BtnTitleSelect4, "UiHiddenOtherAbout", () => ModMain.FrmOtherLeft?.PageGet(PageSubType.OtherAbout));
		yield return () => GetVisibleSubTab(BtnTitleSelect4, "UiHiddenOtherTest", () => ModMain.FrmOtherLeft?.PageGet(PageSubType.OtherTest));
	}

	private static FrameworkElement GetVisibleSubTab(MyRadioButton tab, string setting, Func<object> getPage)
	{
		return tab.Visibility == Visibility.Visible && (PageSetupUI.HiddenForceShow || !Settings.Get<bool>(setting))
			? (FrameworkElement)getPage()
			: null;
	}

	private double _sidebarTargetWidth;

	private void PanMainLeft_Resize(double newWidth)
	{
		if (Math.Abs(newWidth - _sidebarTargetWidth) < 0.1)
		{
			return;
		}
		_sidebarTargetWidth = newWidth;
		const int duration = 180;
		var easing = new ModAnimation.AniEaseOutFluent(newWidth > 0
			? ModAnimation.AniEasePower.ExtraStrong : ModAnimation.AniEasePower.Middle);
		ModAnimation.AniStart(new[]
		{
			ModAnimation.AaDoubleTo(SidebarViewport, FrameworkElement.WidthProperty, newWidth, duration, ease: easing),
			ModAnimation.AaOpacityTo(RectLeftShadow, newWidth > 0 ? 1 : 0, duration, ease: ModAnimation.EaseLinearDefault),
			ModAnimation.AaCode(() => PanMainRight?.ReleaseSidebarWidth(), After: true)
		}, "FrmMain LeftChange");
	}



	public void DragTick()
	{
		if (ModMain.DragControl != null && Mouse.LeftButton != MouseButtonState.Pressed)
		{
			DragStop();
		}
	}

	public void DragDoing()
	{
		if (ModMain.DragControl != null)
		{
			if (Mouse.LeftButton == MouseButtonState.Pressed)
			{
				NewLateBinding.LateCall(ModMain.DragControl, null, "DragDoing", new object[0], null, null, null, IgnoreReturn: true);
			}
			else
			{
				DragStop();
			}
		}
	}

	public void DragStop()
	{
		ModBase.RunInUi(() =>
		{
			if (ModMain.DragControl != null)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(ModMain.DragControl);
				ModMain.DragControl = null;
				NewLateBinding.LateCall(objectValue, null, "DragStop", new object[0], null, null, null, IgnoreReturn: true);
			}
		});
	}

	private void BtnExtraMusic_Click(object sender, EventArgs e)
	{
		ModMusic.MusicControlPause();
	}

	private void BtnExtraMusic_RightClick(object sender, EventArgs e)
	{
		ModMusic.MusicControlNext();
	}

	private void BtnExtraDownload_Click(object sender, EventArgs e)
	{
		PageChange(PageType.TaskManager);
	}

	private bool BtnExtraDownload_ShowCheck()
	{
		if (ModNet.HasDownloadingTask())
		{
			return !(PageCurrent == PageType.TaskManager);
		}
		return false;
	}

	public void AprilGiveup()
	{
		if (ModMain.IsAprilEnabled && !ModMain.IsAprilGiveup)
		{
			ModMain.Hint("=D", ModMain.HintType.Green);
			ModMain.IsAprilGiveup = true;
			ModMain.FrmLaunchLeft.AprilScaleTrans.ScaleX = 1.0;
			ModMain.FrmLaunchLeft.AprilScaleTrans.ScaleY = 1.0;
			BtnExtraApril.ShowRefresh();
		}
	}

	public bool BtnExtraApril_ShowCheck()
	{
		if (ModMain.IsAprilEnabled && !ModMain.IsAprilGiveup)
		{
			return PageCurrent == PageType.Launch;
		}
		return false;
	}

	public void BtnExtraShutdown_Click()
	{
		try
		{
			if (ModLaunch.McLaunchLoaderReal != null)
			{
				ModLaunch.McLaunchLoaderReal.Cancel();
			}
			foreach (ModWatcher.Watcher mcWatcher in ModWatcher.McWatcherList)
			{
				mcWatcher.Kill();
			}
			ModMain.Hint("已关闭运行中的 Minecraft！", ModMain.HintType.Green);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "强制关闭所有 Minecraft 失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	public bool BtnExtraShutdown_ShowCheck()
	{
		return ModWatcher.HasRunningMinecraft;
	}

	public void BackToTop()
	{
		MyScrollViewer myScrollViewer = BtnExtraBack_GetRealChild();
		if (myScrollViewer != null)
		{
			myScrollViewer.PerformVerticalOffsetDelta(0.0 - myScrollViewer.VerticalOffset);
		}
		else
		{
			Logger.Error("无法返回顶部，未找到合适的 RealScroll", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
		}
	}

	private bool BtnExtraBack_ShowCheck()
	{
		MyScrollViewer myScrollViewer = BtnExtraBack_GetRealChild();
		if (myScrollViewer != null && myScrollViewer.Visibility == Visibility.Visible)
		{
			return myScrollViewer.VerticalOffset > Height + (double)((!BtnExtraBack.Show) ? 700 : 0);
		}
		return false;
	}

	private MyScrollViewer BtnExtraBack_GetRealChild()
	{
		var page = PanMainRight.DisplayedPage;
		return page?.FindName(page.PanScroll) as MyScrollViewer;
	}

	private void FormMain_MouseMove(object sender, MouseEventArgs e)
	{
		lastMouseArg = e;
	}

	// 2.14：启动弹出动画改为「首帧绘制完成后再开始」。
	// 整窗首次布局 + 模糊背景光栅化要一两百毫秒，之前动画与它同时开始，前几帧被吃掉，看起来就是开启动画卡一下。
	private void StartFormShowAnimationDeferred()
	{
		if (FormShowStarted)
		{
			return;
		}
		int frameCount = 0;
		EventHandler onFrame = null;
		System.Windows.Threading.DispatcherTimer fallback = new System.Windows.Threading.DispatcherTimer();
		fallback.Interval = TimeSpan.FromMilliseconds(700.0);
		System.Action start = null;
		start = delegate
		{
			if (FormShowStarted)
			{
				return;
			}
			FormShowStarted = true;
			fallback.Stop();
			if (onFrame != null)
			{
				CompositionTarget.Rendering -= onFrame;
			}
			// 启动动画期间给背景套动画缓存，模糊背景只光栅化一次，动画每帧只做合成
			ModAnimation.AniCacheBegin(PanBack);
			ModAnimation.AniStart(new ModAnimation.AniData[5]
			{
				ModAnimation.AaCode(() =>
				{
					ModAnimation.AniControlEnabled--;
				}, 50),
				ModAnimation.AaOpacity(this, (double)Settings.Get<int>("UiLauncherTransparent") / 1000.0 + 0.4, 250, 100),
				ModAnimation.AaDouble((object i) =>
				{
					TranslateTransform transformPos;
					(transformPos = TransformPos).Y = Conversions.ToDouble(Operators.AddObject(transformPos.Y, i));
				}, 0.0 - TransformPos.Y, 600, 100, new ModAnimation.AniEaseOutBack(ModAnimation.AniEasePower.Weak)),
				ModAnimation.AaDouble((object i) =>
				{
					RotateTransform transformRotate;
					(transformRotate = TransformRotate).Angle = Conversions.ToDouble(Operators.AddObject(transformRotate.Angle, i));
				}, 0.0 - TransformRotate.Angle, 500, 100, new ModAnimation.AniEaseOutBack(ModAnimation.AniEasePower.Weak)),
				ModAnimation.AaCode(() =>
				{
					PanBack.RenderTransform = null;
					ModAnimation.AniCacheEnd(PanBack);
					IsWindowLoadFinished = true;
					PrepareTabsWhenIdle();
					Logger.Info($"DPI：{ModBase.DPI}，系统版本：{Environment.OSVersion.VersionString}，PCL 位置：{ModBase.PathExe}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\FormMain.xaml.vb");
				}, 0, After: true)
			}, "Form Show");
		};
		onFrame = delegate
		{
			frameCount++;
			if (frameCount >= 2)
			{
				start();
			}
		};
		CompositionTarget.Rendering += onFrame;
		fallback.Tick += delegate
		{
			start();
		};
		fallback.Start();
	}

	private bool FormShowStarted;







	[CompilerGenerated]
	private void _Lambda_0024__3_002D0()
	{
		WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
		_0024STATIC_0024_002Ector_00242001_0024Helper.HwndIntPtrSource = HwndSource.FromHwnd(windowInteropHelper.Handle);
		_0024STATIC_0024_002Ector_00242001_0024Helper.AddHook();
	}

	[CompilerGenerated]
	private void _Lambda_0024__3_002D1()
	{
		_0024STATIC_0024_002Ector_00242001_0024Helper.RemoveDragHook();
	}

	[CompilerGenerated]
	private void _Lambda_0024__3_002D2()
	{
		FileDrag(_0024STATIC_0024_002Ector_00242001_0024Helper.DropFilePaths);
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (PanBack != null)
		{
			MouseEventHandler value2 = (object a0, MouseEventArgs a1) =>
			{
				DragDoing();
			};
			PanBack.MouseMove += value2;
		}
		if (PanTitle != null)
		{
			MouseButtonEventHandler value2 = FormDragMove;
			PanTitle.MouseLeftButtonDown += value2;
		}
		if (BtnTitleClose != null)
		{
			MyIconButton.ClickEventHandler obj = (object a0, EventArgs a1) =>
			{
				BtnTitleClose_Click(RuntimeHelpers.GetObjectValue(a0), (RoutedEventArgs)a1);
			};
			BtnTitleClose.Click += obj;
		}
		if (BtnTitleMin != null)
		{
			MyIconButton.ClickEventHandler obj = (object a0, EventArgs a1) =>
			{
				BtnTitleMin_Click();
			};
			BtnTitleMin.Click += obj;
		}
		if (BtnTitleSelect0 != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				BtnTitleSelect_Click((MyRadioButton)a0, a1);
			};
			BtnTitleSelect0.Check += obj;
		}
		if (BtnTitleSelect1 != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				BtnTitleSelect_Click((MyRadioButton)a0, a1);
			};
			BtnTitleSelect1.Check += obj;
		}
		if (BtnTitleSelect3 != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				BtnTitleSelect_Click((MyRadioButton)a0, a1);
			};
			BtnTitleSelect3.Check += obj;
		}
		if (BtnTitleSelect4 != null)
		{
			MyRadioButton.CheckEventHandler obj = (object a0, bool a1) =>
			{
				BtnTitleSelect_Click((MyRadioButton)a0, a1);
			};
			BtnTitleSelect4.Check += obj;
		}
		if (BtnTitleInner != null)
		{
			MyIconButton.ClickEventHandler obj = (object a0, EventArgs a1) =>
			{
				PageBack();
			};
			BtnTitleInner.Click += obj;
		}
		if (PanMainLeft != null)
		{
			SizeChangedEventHandler value2 = PanMainLeft_SizeChanged;
			PanMainLeft.SizeChanged += value2;
		}
		if (BtnExtraBack != null)
		{
			MyExtraButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				BackToTop();
			};
			BtnExtraBack.Click += obj;
		}
		if (BtnExtraDownload != null)
		{
			MyExtraButton.ClickEventHandler obj = BtnExtraDownload_Click;
			BtnExtraDownload.Click += obj;
		}
		if (BtnExtraApril != null)
		{
			MyExtraButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				AprilGiveup();
			};
			BtnExtraApril.Click += obj;
		}
		if (BtnExtraShutdown != null)
		{
			MyExtraButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				BtnExtraShutdown_Click();
			};
			BtnExtraShutdown.Click += obj;
		}
		if (BtnExtraMusic != null)
		{
			MyExtraButton.ClickEventHandler obj = BtnExtraMusic_Click;
			BtnExtraMusic.Click += obj;
			MyExtraButton.RightClickEventHandler obj2 = BtnExtraMusic_RightClick;
			BtnExtraMusic.RightClick += obj2;
		}
		if (PanMsg != null)
		{
			MouseButtonEventHandler value2 = FormDragMove;
			PanMsg.MouseLeftButtonDown += value2;
		}
	}
}
