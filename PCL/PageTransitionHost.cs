using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using CrystalNyaCore;

namespace PCL;

public sealed class PageTransitionHost : Grid
{
	private sealed class PageLayer : Border
	{
		internal MyPageRight Page { get; }

		internal PageLayer(MyPageRight page, bool visible)
		{
			Page = page;
			Child = page;
			Opacity = visible ? 1 : 0;
			IsHitTestVisible = visible;
			Grid.SetIsSharedSizeScope(this, true);
		}
	}

	private readonly string _animationName = "Right page transition " + ModBase.GetUuid();
	private PageLayer _active;
	private PageLayer _preparing;
	private PageLayer _outgoing;
	private (MyPageRight Page, bool Reload, int ExitTime)? _queuedNavigation;
	private bool _activating;
	private int _exitTime;
	private bool _waitingForSidebarWidth;
	private double? _destinationWidth;

	internal MyPageRight DisplayedPage => _active?.Page;
	internal bool IsTransitioning => _preparing != null || _outgoing != null || _activating;
	internal event Action DisplayedPageChanged;

	internal void HoldForSidebarChange()
	{
		_waitingForSidebarWidth = true;
		FreezeLayer(_active);
		FreezeLayer(_outgoing);
	}

	internal void SetSidebarDestination(double width)
	{
		_waitingForSidebarWidth = false;
		_destinationWidth = width > 0 ? width : null;
		if (_preparing is { } layer)
		{
			SetLayerWidth(layer, _destinationWidth);
			if (layer.Page.IsLoaded)
			{
				PrepareAfterLayout(layer);
			}
		}
		else if (_outgoing != null)
		{
			SetLayerWidth(_active, _destinationWidth);
		}
	}

	internal void ReleaseSidebarWidth()
	{
		if (_waitingForSidebarWidth)
		{
			return;
		}
		_destinationWidth = null;
		SetLayerWidth(_active, null);
		SetLayerWidth(_preparing, null);
	}

	private static void FreezeLayer(PageLayer layer)
	{
		if (layer?.ActualWidth > 0 && double.IsNaN(layer.Width))
		{
			SetLayerWidth(layer, layer.ActualWidth);
		}
	}

	private static void SetLayerWidth(PageLayer layer, double? width)
	{
		if (layer != null)
		{
			layer.Width = width ?? double.NaN;
			layer.HorizontalAlignment = width.HasValue ? HorizontalAlignment.Left : HorizontalAlignment.Stretch;
		}
	}

	internal void SetInitialPage(MyPageRight page)
	{
		_active = new PageLayer(page, visible: true);
		Children.Add(_active);
	}

	internal void Navigate(MyPageRight page, bool reload, int exitTime)
	{
		if (_outgoing != null || _activating)
		{
			_queuedNavigation = (page, reload, exitTime);
			return;
		}

		if (_preparing != null)
		{
			if (ReferenceEquals(page, _preparing.Page))
			{
				return;
			}
			var abandoned = _preparing;
			_preparing = null;
			abandoned.Page.Loaded -= PreparingPageLoaded;
			RemoveLayer(abandoned);
			abandoned.Page.PageOnForceExit();
		}

		if (ReferenceEquals(page, DisplayedPage))
		{
			if (reload)
			{
				ShowPage(_active, reload: true);
			}
			return;
		}

		var layer = new PageLayer(page, visible: false);
		SetLayerWidth(layer, _destinationWidth);
		_preparing = layer;
		_exitTime = exitTime;
		page.Loaded += PreparingPageLoaded;
		Children.Add(layer);
		if (page.IsLoaded)
		{
			PrepareAfterLayout(layer);
		}
	}

	private void PreparingPageLoaded(object sender, RoutedEventArgs e)
	{
		if (_preparing is { } layer && ReferenceEquals(layer.Page, sender))
		{
			PrepareAfterLayout(layer);
		}
	}

	private void PrepareAfterLayout(PageLayer layer)
	{
		layer.Page.Loaded -= PreparingPageLoaded;
		// Descendant Loaded handlers initialize loaders before the incoming layer is shown.
		Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
		{
			if (_waitingForSidebarWidth || !ReferenceEquals(_preparing, layer))
			{
				return;
			}
			StartTransition(layer);
		}));
	}

	private void StartTransition(PageLayer incoming)
	{
		_preparing = null;
		_outgoing = _active;
		if (_outgoing == null)
		{
			ShowPage(incoming);
			return;
		}

		_outgoing.IsHitTestVisible = false;
		try
		{
			_outgoing.Page.BeginNavigationExit();
		}
		catch (Exception ex)
		{
			Logger.Warn(ex, "播放页面退场动画失败", (LogBehavior)0, "PageTransitionHost");
		}
		// Page lifecycle callbacks may show a modal dialog. Run them after the animation tick
		// so the dialog's own animations can advance inside its nested dispatcher frame.
		ModAnimation.AniStart(ModAnimation.AaCode(() =>
			Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() => FinishTransition(incoming))),
			_exitTime), _animationName);
	}

	private void FinishTransition(PageLayer incoming)
	{
		var outgoing = _outgoing;
		var queued = TakeQueuedNavigation();
		if (queued is { } next && !ReferenceEquals(next.Page, incoming.Page))
		{
			RemoveLayer(incoming);
			incoming.Page.PageOnForceExit();
			try
			{
				outgoing.Page.CancelNavigationExit();
			}
			finally
			{
				outgoing.IsHitTestVisible = true;
				_outgoing = null;
				NavigateQueued(TakeQueuedNavigation() ?? next);
			}
			return;
		}

		RemoveLayer(outgoing);
		outgoing.Page.PageOnForceExit();
		_outgoing = null;
		ShowPage(incoming);
	}

	private void ShowPage(PageLayer layer, bool reload = false)
	{
		_active = layer;
		_activating = true;
		try
		{
			if (reload)
			{
				layer.IsHitTestVisible = false;
				layer.Page.BeginNavigationExit();
				layer.Page.PageOnForceExit();
			}
			layer.Page.PageOnEnter();
		}
		catch (Exception ex)
		{
			Logger.Error(ex, "初始化切入页面失败", (LogBehavior)2, "PageTransitionHost");
		}
		finally
		{
			layer.Opacity = 1;
			layer.IsHitTestVisible = true;
			_activating = false;
		}
		DisplayedPageChanged?.Invoke();
		NavigateQueued(TakeQueuedNavigation());
	}

	private (MyPageRight Page, bool Reload, int ExitTime)? TakeQueuedNavigation()
	{
		var queued = _queuedNavigation;
		_queuedNavigation = null;
		return queued;
	}

	private void NavigateQueued((MyPageRight Page, bool Reload, int ExitTime)? queued)
	{
		if (queued is { } next)
		{
			Navigate(next.Page, next.Reload, next.ExitTime);
		}
	}

	private void RemoveLayer(PageLayer layer)
	{
		Children.Remove(layer);
		layer.Child = null;
	}
}
