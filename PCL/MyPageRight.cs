using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

public class MyPageRight : AdornerDecorator
{
	public enum PageStates
	{
		Empty,
		LoaderWait,
		LoaderEnter,
		LoaderStayForce,
		LoaderStay,
		LoaderExit,
		ContentEnter,
		ContentStay,
		ContentExit,
		PageExit
	}

	public delegate void PageEnterEventHandler();

	public delegate void PageExitEventHandler();

	[CompilerGenerated]
	internal sealed class _Closure_0024__19_002D0<_0024CLS0, _0024CLS1>
	{
		public Action<ModLoader.LoaderTask<_0024CLS0, _0024CLS1>> _0024VB_0024Local_FinishedInvoke;

		public ModLoader.LoaderTask<_0024CLS0, _0024CLS1> _0024VB_0024Local_RealLoader;

		public MyPageRight _0024VB_0024Me;

		public _Closure_0024__19_002D0(_Closure_0024__19_002D0<_0024CLS0, _0024CLS1> arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_FinishedInvoke = arg0._0024VB_0024Local_FinishedInvoke;
				_0024VB_0024Local_RealLoader = arg0._0024VB_0024Local_RealLoader;
			}
		}

		internal void _Lambda_0024__0()
		{
			_0024VB_0024Me.ApplyOrDeferLoaderResult(() =>
				_0024VB_0024Local_FinishedInvoke(_0024VB_0024Local_RealLoader));
		}

		internal void _Lambda_0024__5()
		{
			if (_0024VB_0024Local_RealLoader.State == ModBase.LoadState.Failed)
			{
				_0024VB_0024Me.PageLoaderRestart();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__19_002D1<_0024CLS0, _0024CLS1>
	{
		public ModLoader.LoaderBase _0024VB_0024Local_Loader;

		public ModBase.LoadState _0024VB_0024Local_NewState;

		public ModBase.LoadState _0024VB_0024Local_OldState;

		public MyPageRight _0024VB_0024Me;

		public _Closure_0024__19_002D1(_Closure_0024__19_002D1<_0024CLS0, _0024CLS1> arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Loader = arg0._0024VB_0024Local_Loader;
				_0024VB_0024Local_NewState = arg0._0024VB_0024Local_NewState;
				_0024VB_0024Local_OldState = arg0._0024VB_0024Local_OldState;
			}
		}

		internal void _Lambda_0024__3()
		{
			_0024VB_0024Me.PageLoaderState(_0024VB_0024Local_Loader, _0024VB_0024Local_NewState, _0024VB_0024Local_OldState);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__20_002D0<_0024CLS0>
	{
		public Action<ModLoader.LoaderCombo<_0024CLS0>> _0024VB_0024Local_FinishedInvoke;

		public ModLoader.LoaderCombo<_0024CLS0> _0024VB_0024Local_RealLoader;

		public MyPageRight _0024VB_0024Me;

		public _Closure_0024__20_002D0(_Closure_0024__20_002D0<_0024CLS0> arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_FinishedInvoke = arg0._0024VB_0024Local_FinishedInvoke;
				_0024VB_0024Local_RealLoader = arg0._0024VB_0024Local_RealLoader;
			}
		}

		internal void _Lambda_0024__0()
		{
			_0024VB_0024Me.ApplyOrDeferLoaderResult(() =>
				_0024VB_0024Local_FinishedInvoke(_0024VB_0024Local_RealLoader));
		}

		internal void _Lambda_0024__5()
		{
			if (_0024VB_0024Local_RealLoader.State == ModBase.LoadState.Failed)
			{
				_0024VB_0024Me.PageLoaderRestart();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__20_002D1<_0024CLS0>
	{
		public ModLoader.LoaderBase _0024VB_0024Local_Loader;

		public ModBase.LoadState _0024VB_0024Local_NewState;

		public ModBase.LoadState _0024VB_0024Local_OldState;

		public MyPageRight _0024VB_0024Me;

		public _Closure_0024__20_002D1(_Closure_0024__20_002D1<_0024CLS0> arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Loader = arg0._0024VB_0024Local_Loader;
				_0024VB_0024Local_NewState = arg0._0024VB_0024Local_NewState;
				_0024VB_0024Local_OldState = arg0._0024VB_0024Local_OldState;
			}
		}

		internal void _Lambda_0024__3()
		{
			_0024VB_0024Me.PageLoaderState(_0024VB_0024Local_Loader, _0024VB_0024Local_NewState, _0024VB_0024Local_OldState);
		}
	}

	public int PageUuid;

	private static readonly object PanScrollProperty = DependencyProperty.Register("PanScroll", typeof(string), typeof(MyPageRight), new PropertyMetadata(null));

	private PageStates _PageState;

	private ModLoader.LoaderBase PageLoader;

	private object PageLoaderInputInvoke;

	private MyLoading PageLoaderUi;

	private FrameworkElement PanLoader;

	private FrameworkElement PanContent;

	private FrameworkElement PanAlways;

	private bool PageLoaderAutoRun;

	public List<FrameworkElement> DisabledPageAnimControls;

	public string PanScroll
	{
		get
		{
			return Conversions.ToString(GetValue((DependencyProperty)PanScrollProperty));
		}
		set
		{
			object[] array = new object[2] { PanScrollProperty, value };
			object[] array2 = array;
			bool[] array3 = new bool[2] { false, true };
			bool[] array4 = array3;
			NewLateBinding.LateCall(this, null, "SetValue", array, null, null, array3, IgnoreReturn: true);
			if (array4[1])
			{
				value = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(string));
			}
		}
	}

	public PageStates PageState
	{
		get
		{
			return _PageState;
		}
		set
		{
			if (_PageState != value)
			{
				_PageState = value;
				Logger.Trace($"页面状态切换为 {value}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
			}
		}
	}

	public event PageEnterEventHandler PageEnter;

	public event PageExitEventHandler PageExit;

	public MyPageRight()
	{
		PageUuid = ModBase.GetUuid();
		_PageState = PageStates.Empty;
		DisabledPageAnimControls = new List<FrameworkElement>();
	}

	public void PageLoaderInit<TIn, TOut>(MyLoading LoaderUi, FrameworkElement PanLoader, FrameworkElement PanContent, FrameworkElement PanAlways, ModLoader.LoaderTask<TIn, TOut> RealLoader, Action<ModLoader.LoaderTask<TIn, TOut>> FinishedInvoke = null, Func<TIn> InputInvoke = null, bool AutoRun = true)
	{
		_Closure_0024__19_002D0<TIn, TOut> arg = default;
		_Closure_0024__19_002D0<TIn, TOut> CS_0024_003C_003E8__locals19 = new _Closure_0024__19_002D0<TIn, TOut>(arg);
		CS_0024_003C_003E8__locals19._0024VB_0024Me = this;
		CS_0024_003C_003E8__locals19._0024VB_0024Local_RealLoader = RealLoader;
		CS_0024_003C_003E8__locals19._0024VB_0024Local_FinishedInvoke = FinishedInvoke;
		this.PanLoader = PanLoader;
		this.PanContent = PanContent;
		this.PanAlways = PanAlways;
		PageLoader = CS_0024_003C_003E8__locals19._0024VB_0024Local_RealLoader;
		PageLoaderUi = LoaderUi;
		PageLoaderInputInvoke = InputInvoke;
		PageLoaderAutoRun = AutoRun;
		if (CS_0024_003C_003E8__locals19._0024VB_0024Local_FinishedInvoke != null)
		{
			CS_0024_003C_003E8__locals19._0024VB_0024Local_RealLoader.PreviewFinish += (ModLoader.LoaderBase a0) =>
			{
				CS_0024_003C_003E8__locals19._Lambda_0024__0();
			};
		}
		CS_0024_003C_003E8__locals19._0024VB_0024Local_RealLoader.OnStateChangedUi += (ModLoader.LoaderBase Loader, ModBase.LoadState NewState, ModBase.LoadState OldState) =>
		{
			_Closure_0024__19_002D1<TIn, TOut> arg2 = default;
			_Closure_0024__19_002D1<TIn, TOut> CS_0024_003C_003E8__locals23 = new _Closure_0024__19_002D1<TIn, TOut>(arg2);
			CS_0024_003C_003E8__locals23._0024VB_0024Me = this;
			CS_0024_003C_003E8__locals23._0024VB_0024Local_Loader = Loader;
			CS_0024_003C_003E8__locals23._0024VB_0024Local_NewState = NewState;
			CS_0024_003C_003E8__locals23._0024VB_0024Local_OldState = OldState;
			ModBase.RunInUi(() =>
			{
				CS_0024_003C_003E8__locals23._0024VB_0024Me.PageLoaderState(CS_0024_003C_003E8__locals23._0024VB_0024Local_Loader, CS_0024_003C_003E8__locals23._0024VB_0024Local_NewState, CS_0024_003C_003E8__locals23._0024VB_0024Local_OldState);
			});
		};
		PanLoader.Visibility = Visibility.Collapsed;
		PanContent.Visibility = Visibility.Collapsed;
		if (PanAlways != null)
		{
			PanAlways.Visibility = Visibility.Collapsed;
		}
		if (PageLoaderAutoRun)
		{
			PageLoader.Start(CS_0024_003C_003E8__locals19._0024VB_0024Local_RealLoader.StartGetInput(default, (Func<TIn>)PageLoaderInputInvoke));
		}
		if (PageLoader.State == ModBase.LoadState.Finished && CS_0024_003C_003E8__locals19._0024VB_0024Local_FinishedInvoke != null)
		{
			ModBase.RunInUiWait(() =>
			{
				CS_0024_003C_003E8__locals19._0024VB_0024Local_FinishedInvoke(CS_0024_003C_003E8__locals19._0024VB_0024Local_RealLoader);
			});
		}
		PageLoaderUi.State = CS_0024_003C_003E8__locals19._0024VB_0024Local_RealLoader;
		PageLoaderUi.Click += (object a0, MouseButtonEventArgs a1) =>
		{
			CS_0024_003C_003E8__locals19._Lambda_0024__5();
		};
	}

	public void PageLoaderInit<TIn>(MyLoading LoaderUi, FrameworkElement PanLoader, FrameworkElement PanContent, FrameworkElement PanAlways, ModLoader.LoaderCombo<TIn> RealLoader, Action<ModLoader.LoaderCombo<TIn>> FinishedInvoke = null, Func<TIn> InputInvoke = null, bool AutoRun = true)
	{
		_Closure_0024__20_002D0<TIn> arg = default;
		_Closure_0024__20_002D0<TIn> CS_0024_003C_003E8__locals18 = new _Closure_0024__20_002D0<TIn>(arg);
		CS_0024_003C_003E8__locals18._0024VB_0024Me = this;
		CS_0024_003C_003E8__locals18._0024VB_0024Local_RealLoader = RealLoader;
		CS_0024_003C_003E8__locals18._0024VB_0024Local_FinishedInvoke = FinishedInvoke;
		this.PanLoader = PanLoader;
		this.PanContent = PanContent;
		this.PanAlways = PanAlways;
		PageLoader = CS_0024_003C_003E8__locals18._0024VB_0024Local_RealLoader;
		PageLoaderUi = LoaderUi;
		PageLoaderInputInvoke = InputInvoke;
		PageLoaderAutoRun = AutoRun;
		if (CS_0024_003C_003E8__locals18._0024VB_0024Local_FinishedInvoke != null)
		{
			CS_0024_003C_003E8__locals18._0024VB_0024Local_RealLoader.PreviewFinish += (ModLoader.LoaderBase a0) =>
			{
				CS_0024_003C_003E8__locals18._Lambda_0024__0();
			};
		}
		CS_0024_003C_003E8__locals18._0024VB_0024Local_RealLoader.OnStateChangedUi += (ModLoader.LoaderBase Loader, ModBase.LoadState NewState, ModBase.LoadState OldState) =>
		{
			_Closure_0024__20_002D1<TIn> arg2 = default;
			_Closure_0024__20_002D1<TIn> CS_0024_003C_003E8__locals22 = new _Closure_0024__20_002D1<TIn>(arg2);
			CS_0024_003C_003E8__locals22._0024VB_0024Me = this;
			CS_0024_003C_003E8__locals22._0024VB_0024Local_Loader = Loader;
			CS_0024_003C_003E8__locals22._0024VB_0024Local_NewState = NewState;
			CS_0024_003C_003E8__locals22._0024VB_0024Local_OldState = OldState;
			ModBase.RunInUi(() =>
			{
				CS_0024_003C_003E8__locals22._0024VB_0024Me.PageLoaderState(CS_0024_003C_003E8__locals22._0024VB_0024Local_Loader, CS_0024_003C_003E8__locals22._0024VB_0024Local_NewState, CS_0024_003C_003E8__locals22._0024VB_0024Local_OldState);
			});
		};
		PanLoader.Visibility = Visibility.Collapsed;
		PanContent.Visibility = Visibility.Collapsed;
		if (PanAlways != null)
		{
			PanAlways.Visibility = Visibility.Collapsed;
		}
		if (PageLoaderAutoRun)
		{
			object obj = null;
			if (PageLoaderInputInvoke != null)
			{
				obj = RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(PageLoaderInputInvoke, new object[0], null));
			}
			PageLoader.Start(RuntimeHelpers.GetObjectValue(obj));
		}
		if (PageLoader.State == ModBase.LoadState.Finished && CS_0024_003C_003E8__locals18._0024VB_0024Local_FinishedInvoke != null)
		{
			ModBase.RunInUiWait(() =>
			{
				CS_0024_003C_003E8__locals18._0024VB_0024Local_FinishedInvoke(CS_0024_003C_003E8__locals18._0024VB_0024Local_RealLoader);
			});
		}
		PageLoaderUi.State = CS_0024_003C_003E8__locals18._0024VB_0024Local_RealLoader;
		PageLoaderUi.Click += (object a0, MouseButtonEventArgs a1) =>
		{
			CS_0024_003C_003E8__locals18._Lambda_0024__5();
		};
	}

	public void PageLoaderRestart(object Input = null, bool IsForceRestart = true)
	{
		if (!PageLoaderAutoRun)
		{
			return;
		}
		if (GeneralUtils.IsGenericInstanceOf((object)PageLoader, typeof(ModLoader.LoaderTask<, >)) || PageLoader is ModLoader.LoaderWorker)
		{
			ModLoader.LoaderBase pageLoader = PageLoader;
			ModLoader.LoaderBase pageLoader2 = PageLoader;
			object[] array = new object[2] { Input, null };
			ref object pageLoaderInputInvoke = ref PageLoaderInputInvoke;
			array[1] = pageLoaderInputInvoke;
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, true };
			bool[] array4 = array3;
			object obj = NewLateBinding.LateGet(pageLoader2, null, "StartGetInput", array, null, null, array3);
			if (array4[0])
			{
				Input = RuntimeHelpers.GetObjectValue(array2[0]);
			}
			if (array4[1])
			{
				pageLoaderInputInvoke = RuntimeHelpers.GetObjectValue(array2[1]);
			}
			pageLoader.Start(RuntimeHelpers.GetObjectValue(obj), IsForceRestart);
		}
		else
		{
			if (Input == null && PageLoaderInputInvoke != null)
			{
				Input = RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(PageLoaderInputInvoke, new object[0], null));
			}
			PageLoader.Start(RuntimeHelpers.GetObjectValue(Input), IsForceRestart);
		}
	}

	private Action _pendingLoaderResult;

	private void ApplyOrDeferLoaderResult(Action apply)
	{
		ModBase.RunInUiWait(() =>
		{
			if (PageState == PageStates.PageExit || PageState == PageStates.ContentExit)
			{
				_pendingLoaderResult = apply;
			}
			else
			{
				_pendingLoaderResult = null;
				apply();
			}
		});
	}

	private void ApplyPendingLoaderResult()
	{
		Action result = _pendingLoaderResult;
		_pendingLoaderResult = null;
		try
		{
			result?.Invoke();
		}
		catch (Exception ex)
		{
			Logger.Error(ex, "应用延迟的页面加载结果失败", (LogBehavior)2, "PageRight");
		}
	}

	private PageStates? _navigationExitState;

	internal void BeginNavigationExit()
	{
		_navigationExitState = PageState;
		PageOnExit();
	}

	internal void CancelNavigationExit()
	{
		if (_navigationExitState is not PageStates prior)
		{
			return;
		}
		CancelPageMotion();
		_navigationExitState = null;
		PageState = prior switch
		{
			PageStates.ContentEnter => PageStates.ContentStay,
			PageStates.LoaderEnter or PageStates.LoaderExit or PageStates.LoaderStayForce => PageStates.LoaderStay,
			_ => prior
		};
		ApplyPendingLoaderResult();
		if (PageState == PageStates.ContentExit)
		{
			// A refresh can finish hiding its content before a queued navigation is canceled.
			PageOnEnter();
		}
		else if (PageState == PageStates.LoaderWait)
		{
			if (PageLoader?.State == ModBase.LoadState.Loading)
			{
				BeginLoaderWait();
			}
			else
			{
				PageState = PageStates.ContentEnter;
				TriggerEnterAnimation(HeaderForEnter(), PanContent);
			}
		}
		else if (PageState == PageStates.LoaderStay && PageLoader?.State != ModBase.LoadState.Loading)
		{
			PageState = PageStates.LoaderExit;
			TriggerExitAnimation(PanLoader);
		}
	}

	public void PageOnEnter()
	{
		ApplyPendingLoaderResult();
		Logger.Trace("已触发 PageOnEnter", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		try
		{
			PageEnter?.Invoke();
		}
		catch (Exception ex)
		{
			Logger.Error(ex, "初始化切入页面失败", (LogBehavior)2, "PageRight");
		}
		switch (PageState)
		{
		case PageStates.Empty:
		case PageStates.PageExit:
			if (PageLoader == null || PageLoader.State == ModBase.LoadState.Finished || PageLoader.State == ModBase.LoadState.Waiting || PageLoader.State == ModBase.LoadState.Canceled)
			{
				PageState = PageStates.ContentEnter;
				TriggerEnterAnimation(PanAlways, (FrameworkElement)(PanContent ?? Child));
			}
			else if (PageLoader.State == ModBase.LoadState.Loading)
			{
				BeginLoaderWait();
			}
			else
			{
				PageState = PageStates.LoaderEnter;
				TriggerEnterAnimation(PanAlways, PanLoader);
			}
			break;
		case PageStates.ContentExit:
			if (PageLoader == null || PageLoader.State == ModBase.LoadState.Finished || PageLoader.State == ModBase.LoadState.Waiting || PageLoader.State == ModBase.LoadState.Canceled)
			{
				PageState = PageStates.ContentEnter;
				TriggerEnterAnimation((FrameworkElement)(PanContent ?? Child));
			}
			else if (PageLoader.State == ModBase.LoadState.Loading)
			{
				BeginLoaderWait();
			}
			else
			{
				PageState = PageStates.LoaderEnter;
				TriggerEnterAnimation(PanLoader);
			}
			break;
		default:
			Logger.Warn("在状态为 " + PageState.ToString() + " 时触发了 PageOnEnter 事件，已忽略", (LogBehavior)0, "PageRight");
			break;
		case PageStates.ContentEnter:
			break;
		}
	}

	public void PageOnExit()
	{
		Logger.Trace("已触发 PageOnExit", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		try
		{
			PageExit?.Invoke();
		}
		catch (Exception ex)
		{
			Logger.Error(ex, "处理页面退出失败", (LogBehavior)2, "PageRight");
		}
		switch (PageState)
		{
		case PageStates.ContentEnter:
		case PageStates.ContentStay:
			PageState = PageStates.PageExit;
			TriggerExitAnimation(PanAlways, (FrameworkElement)(PanContent ?? Child));
			break;
		case PageStates.LoaderEnter:
		case PageStates.LoaderStayForce:
		case PageStates.LoaderStay:
			PageState = PageStates.PageExit;
			TriggerExitAnimation(PanAlways, PanLoader);
			break;
		case PageStates.LoaderWait:
			PageState = PageStates.PageExit;
			TriggerExitAnimation(PanAlways);
			break;
		case PageStates.LoaderExit:
		case PageStates.ContentExit:
			PageState = PageStates.PageExit;
			TriggerExitAnimation(PanAlways, PanContent, PanLoader);
			break;
		case PageStates.Empty:
		case PageStates.PageExit:
			break;
		}
	}

	public void PageOnForceExit()
	{
		_navigationExitState = null;
		CancelPageMotion();
		if (PageState == PageStates.Empty)
		{
			return;
		}
		Logger.Trace("已触发 PageOnForceExit", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		PageState = PageStates.Empty;
		if (PageLoader == null)
		{
			if (Child != null)
			{
				Child.Visibility = Visibility.Collapsed;
			}
			return;
		}
		PanContent.Visibility = Visibility.Collapsed;
		PanLoader.Visibility = Visibility.Collapsed;
		if (PanAlways != null)
		{
			PanAlways.Visibility = Visibility.Collapsed;
		}
	}

	public void PageOnContentExit()
	{
		Logger.Trace("已触发 PageOnContentExit", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		if (PageLoader != null && PageLoader.State == ModBase.LoadState.Loading)
		{
			throw new Exception("在调用 PageOnContentExit 时，加载器不能为 Loading 状态");
		}
		switch (PageState)
		{
		case PageStates.ContentEnter:
		case PageStates.ContentStay:
			PageState = PageStates.ContentExit;
			TriggerExitAnimation(PanContent);
			break;
		case PageStates.LoaderExit:
			PageState = PageStates.ContentExit;
			break;
		case PageStates.LoaderEnter:
		case PageStates.LoaderStayForce:
		case PageStates.LoaderStay:
			PageState = PageStates.ContentExit;
			TriggerExitAnimation(PanLoader);
			break;
		case PageStates.LoaderWait:
			PageOnEnter();
			break;
		case PageStates.Empty:
			if (IsLoaded)
			{
				PageOnEnter();
			}
			break;
		}
	}

	private void PageOnEnterAnimationFinished()
	{
		Logger.Trace("已触发 PageOnEnterAnimationFinished", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		switch (PageState)
		{
		case PageStates.ContentEnter:
			PageState = PageStates.ContentStay;
			break;
		case PageStates.LoaderEnter:
			PageState = PageStates.LoaderStayForce;
			// 2.14：加载在入场动画期间就结束了的话直接进入退出动画，
			// 否则会先摆着一个「已经不转了」的加载卡干等 400ms（看着就是加载动画卡住）。
			if (PageLoader != null && PageLoader.State == ModBase.LoadState.Finished)
			{
				PageState = PageStates.LoaderExit;
				TriggerExitAnimation(PanLoader);
			}
			else
			{
				ModAnimation.AniStart(ModAnimation.AaCode(PageOnLoaderStayFinished, 400), "PageRight PageChange " + Conversions.ToString(PageUuid));
			}
			break;
		default:
			Logger.Warn("在状态为 " + PageState.ToString() + " 时触发了 PageOnEnterAnimationFinished 事件，已忽略", (LogBehavior)0, "PageRight");
			break;
		}
	}

	private void PageOnExitAnimationFinished()
	{
		ApplyPendingLoaderResult();
		Logger.Trace("已触发 PageOnExitAnimationFinished", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		switch (PageState)
		{
		case PageStates.PageExit:
			PageState = PageStates.Empty;
			break;
		case PageStates.ContentExit:
			PageOnEnter();
			break;
		case PageStates.LoaderExit:
			PageState = PageStates.ContentEnter;
			TriggerEnterAnimation(PanContent);
			break;
		default:
			Logger.Warn("在状态为 " + PageState.ToString() + " 时触发了 PageOnExitAnimationFinished 事件，已忽略", (LogBehavior)0, "PageRight");
			break;
		}
	}

	private FrameworkElement HeaderForEnter()
	{
		return PanAlways != null && (PanAlways.Visibility != Visibility.Visible ||
			GetAllAnimControls(PanAlways).Any(_pageMotion.ContainsKey)) ? PanAlways : null;
	}

	private void BeginLoaderWait()
	{
		PageState = PageStates.LoaderWait;
		TransitionPage(new[] { HeaderForEnter() }, entering: true,
			completed: PageOnLoaderWaitFinished, minimumTime: 400);
	}

	private void PageOnLoaderWaitFinished()
	{
		Logger.Trace("已触发 PageOnLoaderWaitFinished", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		PageStates pageState = PageState;
		if (pageState == PageStates.LoaderWait)
		{
			PageState = PageStates.LoaderEnter;
			if (PanAlways != null && PanAlways.Visibility == Visibility.Collapsed)
			{
				TriggerEnterAnimation(PanAlways, PanLoader);
			}
			else
			{
				TriggerEnterAnimation(PanLoader);
			}
			return;
		}
		Logger.Warn("在状态为 " + PageState.ToString() + " 时触发了 PageOnLoaderWaitFinished 事件，已忽略", (LogBehavior)0, "PageRight");
	}

	private void PageOnLoaderStayFinished()
	{
		Logger.Trace("已触发 PageOnLoaderStayFinished", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
		PageStates pageState = PageState;
		if (pageState == PageStates.LoaderStayForce)
		{
			if (PageLoader.State == ModBase.LoadState.Finished)
			{
				PageState = PageStates.LoaderExit;
				TriggerExitAnimation(PanLoader);
			}
			else
			{
				PageState = PageStates.LoaderStay;
			}
			return;
		}
		Logger.Warn("在状态为 " + PageState.ToString() + " 时触发了 PageOnLoaderWaitFinished 事件，已忽略", (LogBehavior)0, "PageRight");
	}


	private void PageLoaderState(object sender, ModBase.LoadState NewState, ModBase.LoadState OldState)
	{
		// 2.14：加载失败时不能停在加载卡上，否则界面会永远显示「正在获取…0%」并不再变化
		if (NewState == ModBase.LoadState.Failed)
		{
			switch (PageState)
			{
			case PageStates.LoaderEnter:
			case PageStates.LoaderStay:
			case PageStates.LoaderStayForce:
				PageState = PageStates.LoaderExit;
				TriggerExitAnimation(PanLoader);
				break;
			case PageStates.LoaderWait:
				PageState = PageStates.ContentEnter;
				TriggerEnterAnimation(HeaderForEnter(), PanContent);
				break;
			case PageStates.ContentExit:
				PageState = PageStates.ContentEnter;
				TriggerEnterAnimation(PanContent);
				break;
			}
			return;
		}
		switch (NewState)
		{
		case ModBase.LoadState.Loading:
		case ModBase.LoadState.Failed:
			if (OldState != ModBase.LoadState.Failed && OldState != ModBase.LoadState.Loading)
			{
				Logger.Trace("已触发 PageLoaderState (Start/Refresh)", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
				switch (PageState)
				{
				case PageStates.ContentEnter:
				case PageStates.ContentStay:
					PageState = PageStates.ContentExit;
					TriggerExitAnimation(PanContent);
					break;
				case PageStates.LoaderExit:
					PageState = PageStates.ContentExit;
					break;
				}
			}
			break;
		case ModBase.LoadState.Waiting:
		case ModBase.LoadState.Finished:
		case ModBase.LoadState.Canceled:
			if (OldState != ModBase.LoadState.Failed && OldState != ModBase.LoadState.Loading)
			{
				break;
			}
			Logger.Trace("已触发 PageLoaderState (Stop/Canceled)", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyPageRight.vb");
			switch (PageState)
			{
			case PageStates.LoaderWait:
				PageState = PageStates.ContentEnter;
				TriggerEnterAnimation(HeaderForEnter(), PanContent);
				break;
				case PageStates.LoaderEnter:
				case PageStates.LoaderStayForce:
			case PageStates.LoaderStay:
				PageState = PageStates.LoaderExit;
				TriggerExitAnimation(PanLoader);
				break;
			}
			break;
		}
	}

	private sealed class PageMotion
	{
		internal Transform BaseTransform;
		internal TransformGroup Bundle;
		internal TranslateTransform Offset;
		internal double Opacity;
	}

	private readonly Dictionary<FrameworkElement, PageMotion> _pageMotion = new();
	private long _motionVersion;

	private void CancelPageMotion()
	{
		_motionVersion++;
		ModAnimation.AniStop(PageAnimationName);
		RestorePageMotion();
	}
	private string PageAnimationName => "PageRight PageChange " + PageUuid;

	public void TriggerEnterAnimation(params FrameworkElement[] Elements)
	{
		TransitionPage(Elements, entering: true);
	}

	public void TriggerExitAnimation(params FrameworkElement[] Elements)
	{
		TransitionPage(Elements, entering: false);
	}

	private void TransitionPage(FrameworkElement[] elements, bool entering, Action completed = null, int minimumTime = 0)
	{
		long motionVersion = ++_motionVersion;
		var sections = elements.Where(element => element != null &&
			(entering || element.Visibility == Visibility.Visible)).Distinct().ToArray();
		if (entering)
		{
			ApplyPendingLoaderResult();
			foreach (var section in sections)
			{
				section.Visibility = Visibility.Visible;
			}
		}

		var controls = sections.SelectMany(section => GetAllAnimControls(section))
			.Where(control => control is MyCard or MyHint or MyExtraTextButton or TextBlock or MyTextButton)
			.Distinct();
		var steps = new List<ModAnimation.AniData>();
		var settle = new ModAnimation.AniEaseOutBack();
		int stagger = 0;
		foreach (var control in controls)
		{
			if (control is MyExtraTextButton extra)
			{
				extra.Show = entering;
				continue;
			}

			var motion = GetPageMotion(control, entering, x: 0, y: -16);
			steps.Add(ModAnimation.AaOpacityTo(control, entering ? motion.Opacity : 0,
				entering ? 100 : 70, stagger, entering ? ModAnimation.EaseOutWeak : ModAnimation.EaseLinearDefault));
			if (entering)
			{
				double remaining = -motion.Offset.Y;
				steps.Add(ModAnimation.AaDouble(motion.Offset, TranslateTransform.YProperty, remaining * 5 / 16,
					250, stagger, ModAnimation.EaseOutFluentDefault));
				steps.Add(ModAnimation.AaDouble(motion.Offset, TranslateTransform.YProperty, remaining * 11 / 16,
					350, stagger, settle));
			}
			else
			{
				steps.Add(ModAnimation.AaDoubleTo(motion.Offset, TranslateTransform.YProperty, -6, 70, stagger,
					ModAnimation.EaseLinearDefault));
			}
			stagger += entering ? 25 : 15;
		}

		var scrollBar = GetFirstScrollViewer(sections);
		if (scrollBar != null)
		{
			var motion = GetPageMotion(scrollBar, entering, x: 10, y: 0, fade: false);
			steps.Add(ModAnimation.AaDoubleTo(motion.Offset, TranslateTransform.XProperty,
				entering ? 0 : 10, entering ? 350 : 90,
				ease: entering ? ModAnimation.EaseOutFluentDefault : new ModAnimation.AniEaseInFluent()));
		}

		if (minimumTime > 0)
		{
			steps.Add(ModAnimation.AaCode(() => { }, minimumTime - 1));
		}
		steps.Add(ModAnimation.AaCode(() =>
		{
			if (!entering && _navigationExitState.HasValue)
			{
				return;
			}
			if (!entering)
			{
				foreach (var section in sections)
				{
					section.Visibility = Visibility.Collapsed;
				}
			}
			RestorePageMotion();
			if (completed != null)
			{
				completed();
			}
			else if (entering)
			{
				PageOnEnterAnimationFinished();
			}
			else
			{
				Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
				{
					if (_motionVersion == motionVersion && !_navigationExitState.HasValue)
					{
						PageOnExitAnimationFinished();
					}
				}));
			}
		}, After: true));
		ModAnimation.AniStart(steps, PageAnimationName);
	}

	private PageMotion GetPageMotion(FrameworkElement element, bool entering, double x, double y, bool fade = true)
	{
		if (_pageMotion.TryGetValue(element, out var current))
		{
			return current;
		}

		var bundle = new TransformGroup();
		Transform baseTransform = element.RenderTransform;
		if (baseTransform != null && baseTransform != Transform.Identity)
		{
			bundle.Children.Add(baseTransform);
		}
		var offset = new TranslateTransform(entering ? x : 0, entering ? y : 0);
		bundle.Children.Add(offset);
		var motion = new PageMotion
		{
			BaseTransform = baseTransform,
			Bundle = bundle,
			Offset = offset,
			Opacity = element.Opacity
		};
		_pageMotion.Add(element, motion);
		element.SetCurrentValue(RenderTransformProperty, bundle);
		if (entering && fade)
		{
			element.SetCurrentValue(OpacityProperty, 0.0);
		}
		return motion;
	}

	private void RestorePageMotion()
	{
		foreach (var pair in _pageMotion)
		{
			var element = pair.Key;
			var motion = pair.Value;
			if (ReferenceEquals(element.RenderTransform, motion.Bundle))
			{
				element.SetCurrentValue(RenderTransformProperty, motion.BaseTransform);
			}
			element.SetCurrentValue(OpacityProperty, motion.Opacity);
		}
		_pageMotion.Clear();
	}

	internal IEnumerable<FrameworkElement> GetAllAnimControls(FrameworkElement Element, bool IgnoreInvisibility = false)
	{
		List<FrameworkElement> AllControls = new List<FrameworkElement>();
		_GetAllAnimControls(Element, ref AllControls, IgnoreInvisibility);
		return AllControls.Except(DisabledPageAnimControls);
	}

	private void _GetAllAnimControls(FrameworkElement Element, ref List<FrameworkElement> AllControls, bool IgnoreInvisibility)
	{
		if (!IgnoreInvisibility && Element.Visibility == Visibility.Collapsed)
		{
			return;
		}
		// 2.14 特性：入场动画覆盖到页面上所有常见控件（原来只动画 MyCard/TextBlock 等 5 类，按钮、输入框、列表项、图片都是瞬间出现）
		// 单页上限 200 个，避免大列表一次性生成太多动画导致卡顿
		if (Element is MyCard || Element is MyHint || Element is MyExtraTextButton || Element is TextBlock || Element is MyTextButton
			|| Element is MyButton || Element is MyIconButton || Element is MyIconTextButton || Element is MyExtraButton
			|| Element is MyCheckBox || Element is MyRadioButton || Element is MyRadioBox || Element is MyListItem
			|| Element is MyComboBox || Element is MyComboBoxItem || Element is MyTextBox || Element is MySlider
			|| Element is MySearchBox || Element is MyLoading || Element is MyImage || Element is MyMenuItem)
		{
			if (AllControls.Count < 60)
			{
				AllControls.Add(Element);
			}
		}
		else if (Element is ContentControl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(((ContentControl)Element).Content);
			if (objectValue != null && objectValue is FrameworkElement)
			{
				_GetAllAnimControls((FrameworkElement)objectValue, ref AllControls, IgnoreInvisibility);
			}
		}
		else
		{
			if (!(Element is Panel))
			{
				return;
			}
			foreach (object child in ((Panel)Element).Children)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(child);
				if (objectValue2 is FrameworkElement)
				{
					_GetAllAnimControls((FrameworkElement)objectValue2, ref AllControls, IgnoreInvisibility);
				}
			}
		}
	}

	private MyScrollBar GetFirstScrollViewer(IEnumerable<FrameworkElement> Elements)
	{
		MyScrollViewer myScrollViewer = null;
		foreach (FrameworkElement Element in Elements)
		{
			if (Element is MyScrollViewer)
			{
				myScrollViewer = (MyScrollViewer)Element;
				goto IL_008d;
			}
			foreach (object child in LogicalTreeHelper.GetChildren(Element))
			{
				object objectValue = RuntimeHelpers.GetObjectValue(child);
				if (!(objectValue is MyScrollViewer))
				{
					continue;
				}
				myScrollViewer = (MyScrollViewer)objectValue;
				goto IL_008d;
			}
		}
		return null;
		IL_008d:
		if (myScrollViewer.ComputedVerticalScrollBarVisibility != Visibility.Visible)
		{
			return null;
		}
		return myScrollViewer.ScrollBar;
	}
}
