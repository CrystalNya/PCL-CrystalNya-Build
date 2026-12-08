using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CrystalNyaCore;

namespace PCL;

public class MyScrollViewer : ScrollViewer
{
	// 2.14 平滑滚动：改成「指数跟随」而不是固定时长的补间。
	// SignalTarget 是滚轮累计出的期望位置，每帧让实际位置按 (1-exp(-dt/τ)) 的比例逼近它：
	//   · 第一帧就会走掉剩余距离的 ~20%，所以很跟手（不会像长补间那样「滚了没反应」）
	//   · 之后剩余量等比衰减，收尾天然平滑、没有突然刹车
	//   · 连续滚轮只是把目标往前推，永远不打断动画，转得再快也不会一顿一顿
	private double SignalTarget = -1.0;

	private long SignalLastTick;

	private TimeSpan? LastRenderTime;

	private long SignalSetTick;

	private bool SignalRunning;
	private DispatcherOperation _selectionReveal;
	private (double Original, double Revealed)? _selectionScroll;

	private const double SignalTau = 0.075;

	private const double SignalMaxSpeed = 2800.0;

	public MyScrollBar ScrollBar;

	public double DeltaMult { get; set; }

	public MyScrollViewer()
	{
		PreviewMouseWheel += MyScrollViewer_PreviewMouseWheel;
		PreviewKeyDown += MyScrollViewer_PreviewKeyDown;
		ScrollChanged += MyScrollViewer_ScrollChanged;
		IsVisibleChanged += MyScrollViewer_IsVisibleChanged;
		Unloaded += (_, _) =>
		{
			StopSignal();
			CancelSelectionReveal();
		};
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			Load();
		};
		PreviewGotKeyboardFocus += MyScrollViewer_PreviewGotKeyboardFocus;
		DeltaMult = 1.0;
	}

	private void MyScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta == 0 || ActualHeight <= 0 || ScrollableHeight <= 0)
		{
			return;
		}

		bool templateScroll = Content is FrameworkElement content && content.TemplatedParent != null;
		bool insidePopup = e.Source is Visual source &&
			PresentationSource.FromVisual(source)?.RootVisual?.GetType().FullName == "System.Windows.Controls.Primitives.PopupRoot";
		if (templateScroll || (!insidePopup && e.Source is not ComboBox { IsDropDownOpen: true } &&
			e.Source is not TextBox { AcceptsReturn: true } && e.Source is not ComboBoxItem))
		{
			e.Handled = true;
			PerformVerticalOffsetDelta(-e.Delta);
		}
	}

	// 2.14：兜底——若某个子控件先把 PreviewMouseWheel 吃掉，冒泡到这里的 wheel 也走同一套平滑滚动
	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		if (!e.Handled && e.Delta != 0 && ScrollableHeight > 0.0)
		{
			e.Handled = true;
			PerformVerticalOffsetDelta(checked(-e.Delta));
			return;
		}
		base.OnMouseWheel(e);
	}

	// 2.14：键盘翻页 / 首尾也走同一套平滑滚动
	private void MyScrollViewer_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (ScrollableHeight <= 0.0 || e.OriginalSource is TextBox)
		{
			return;
		}
		double page = Math.Max(48.0, ViewportHeight - 72.0);
		switch (e.Key)
		{
		case Key.PageDown:
			e.Handled = true;
			PerformVerticalOffsetDelta(page);
			break;
		case Key.PageUp:
			e.Handled = true;
			PerformVerticalOffsetDelta(0.0 - page);
			break;
		case Key.End:
			e.Handled = true;
			PerformVerticalOffsetDelta(ExtentHeight);
			break;
		case Key.Home:
			e.Handled = true;
			PerformVerticalOffsetDelta(0.0 - ExtentHeight);
			break;
		}
	}

	public void PerformVerticalOffsetDelta(double Delta)
	{
		CancelSelectionReveal();
		_selectionScroll = null;
		double max = Math.Max(0.0, ExtentHeight - ViewportHeight);
		if (SignalTarget < 0.0)
		{
			SignalTarget = VerticalOffset;
		}
		SignalTarget = MathUtils.Clamp<double>(SignalTarget + Delta * DeltaMult, 0.0, max);
		if (SignalRunning || Math.Abs(SignalTarget - VerticalOffset) < 0.25)
		{
			return;
		}
		SignalRunning = true;
		SignalLastTick = Stopwatch.GetTimestamp();
		LastRenderTime = null;
		CompositionTarget.Rendering += SignalTick;
	}

	private void SignalTick(object sender, EventArgs e)
	{
		if (e is RenderingEventArgs rendering)
		{
			if (LastRenderTime == rendering.RenderingTime)
			{
				return;
			}
			LastRenderTime = rendering.RenderingTime;
		}
		long nowTick = Stopwatch.GetTimestamp();
		double dt = Math.Min((nowTick - SignalLastTick) / (double)Stopwatch.Frequency, 0.05);
		SignalLastTick = nowTick;
		double max = Math.Max(0.0, ExtentHeight - ViewportHeight);
		double target = MathUtils.Clamp<double>((SignalTarget < 0.0) ? VerticalOffset : SignalTarget, 0.0, max);
		double diff = target - VerticalOffset;
		if (Math.Abs(diff) < 0.25)
		{
			if (diff != 0)
			{
				ScrollToVerticalOffset(target);
			}
			StopSignal();
			return;
		}
		// 指数跟随：与帧率无关；再给一个最大速度，避免一次滚很远时第一帧跳太多
		double step = diff * (1.0 - Math.Exp(0.0 - dt / SignalTau));
		double limit = SignalMaxSpeed * dt;
		if (Math.Abs(step) > limit)
		{
			step = Math.Sign(step) * limit;
		}
		double next = MathUtils.Clamp<double>(VerticalOffset + step, 0.0, max);
		SignalSetTick = ModBase.GetTimeMs();
		ScrollToVerticalOffset(next);
	}

	private void StopSignal()
	{
		SignalRunning = false;
		SignalTarget = -1.0;
		CompositionTarget.Rendering -= SignalTick;
	}

	internal void UpdateSelectionClearance(FrameworkElement clearance, FrameworkElement footer, bool shown, FrameworkElement row)
	{
		if (!shown)
		{
			CancelSelectionReveal();
			clearance.Height = 0;
			if (_selectionScroll is { } scroll && (Math.Abs(VerticalOffset - scroll.Revealed) < 1 ||
				Math.Abs(VerticalOffset - scroll.Original) < 1))
			{
				SetSelectionOffset(scroll.Original);
			}
			_selectionScroll = null;
			return;
		}

		double clearanceHeight = footer.Height + footer.Margin.Bottom + 4;
		if (clearance.Height == 0 && !SignalRunning && VerticalOffset >= ScrollableHeight - 1)
		{
			// Replace a sticky ScrollToBottom before increasing the extent.
			SetSelectionOffset(VerticalOffset);
		}
		clearance.Height = clearanceHeight;
		if (row is null) return;
		CancelSelectionReveal();
		_selectionReveal = Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
		{
			_selectionReveal = null;
			if (!footer.IsHitTestVisible || !row.IsVisible ||
			    GetTemplateChild("PART_ScrollContentPresenter") is not FrameworkElement viewport ||
			    !viewport.IsAncestorOf(row)) return;

			double top = row.TranslatePoint(new Point(), viewport).Y;
			double covered = top + row.ActualHeight - (viewport.ActualHeight - clearanceHeight);
			if (top >= viewport.ActualHeight || covered <= 0) return;
			double target = Math.Min(ScrollableHeight, VerticalOffset + covered);
			if (target <= VerticalOffset) return;

			_selectionScroll = (_selectionScroll?.Original ?? VerticalOffset, target);
			SetSelectionOffset(target);
		}));
	}

	private void CancelSelectionReveal()
	{
		_selectionReveal?.Abort();
		_selectionReveal = null;
	}

	private void SetSelectionOffset(double offset)
	{
		StopSignal();
		ScrollInfo?.SetVerticalOffset(offset);
		ScrollToVerticalOffset(offset);
	}

	private void MyScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		if (e.VerticalChange != 0 && _selectionScroll is { } scroll && Math.Abs(e.VerticalOffset - scroll.Revealed) >= 1)
		{
			_selectionScroll = null;
		}
		// 不是本帧由平滑滚动造成的位移（拖滚动条、ScrollToHome、内容重排…）→ 目标立刻跟随实际位置
		if (e.VerticalChange != 0.0 && ModBase.GetTimeMs() - SignalSetTick > 40L)
		{
			StopSignal();
		}
		if (ModMain.FrmMain != null && (e.VerticalChange != 0.0 || e.ViewportHeightChange != 0.0))
		{
			// 2.14：平滑滚动时 ScrollChanged 每帧都会触发，这里限流一下，别让「回到顶部」按钮的刷新拖累滚动
			long nowTick = ModBase.GetTimeMs();
			if (nowTick - BackButtonTick > 80)
			{
				BackButtonTick = nowTick;
				ModMain.FrmMain.BtnExtraBack.ShowRefresh();
			}
		}
	}

	private static long BackButtonTick;

	private void MyScrollViewer_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!IsVisible)
		{
			StopSignal();
		}
		ModMain.FrmMain?.BtnExtraBack.ShowRefresh();
	}

	private void Load()
	{
		ScrollBar = GetTemplateChild("PART_VerticalScrollBar") as MyScrollBar;
	}

	private void MyScrollViewer_PreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (e.NewFocus != null && e.NewFocus is MySlider)
		{
			e.Handled = true;
		}
	}
}
