using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

public class MyPageLeft : Grid
{
	private sealed class ItemMotion
	{
		internal Transform OriginalTransform;
		internal TransformGroup Transform;
		internal TranslateTransform Offset;
		internal ScaleTransform Scale;
		internal double Opacity;
	}

	private readonly int _animationId = ModBase.GetUuid();
	private readonly Dictionary<FrameworkElement, ItemMotion> _itemsInMotion = new();
	private bool? _originalHitTest;
	private double? _opacityBeforeLoaded;

	public static readonly DependencyProperty AnimatedControlProperty = DependencyProperty.Register("AnimatedControl", typeof(string), typeof(MyPageLeft), new PropertyMetadata(null));

	public string AnimatedControl
	{
		get
		{
			return Conversions.ToString(GetValue(AnimatedControlProperty));
		}
		set
		{
			SetValue(AnimatedControlProperty, value);
		}
	}

	private string AnimationName => "PageLeft PageChange " + _animationId;

	internal bool IsTransitioning => _opacityBeforeLoaded.HasValue || ModAnimation.AniIsRun(AnimationName);

	public void TriggerShowAnimation()
	{
		if (IsLoaded)
		{
			StartEntrance();
			return;
		}

		// 页面可先参与布局，等 Loaded 处理程序填充导航项后再开始淡入。
		_opacityBeforeLoaded ??= Opacity;
		_originalHitTest ??= IsHitTestVisible;
		SetCurrentValue(OpacityProperty, 0.0);
		SetCurrentValue(IsHitTestVisibleProperty, false);
		Loaded -= StartEntranceOnLoaded;
		Loaded += StartEntranceOnLoaded;
	}

	private void StartEntranceOnLoaded(object sender, RoutedEventArgs e)
	{
		StartEntrance();
	}

	private void StartEntrance()
	{
		RestoreOpacityAfterLoaded();
		Transition(entering: true);
	}

	public void TriggerHideAnimation()
	{
		if (_opacityBeforeLoaded.HasValue)
		{
			Loaded -= StartEntranceOnLoaded;
			return;
		}
		Transition(entering: false);
	}

	private void RestoreOpacityAfterLoaded()
	{
		Loaded -= StartEntranceOnLoaded;
		if (_opacityBeforeLoaded is double original)
		{
			_opacityBeforeLoaded = null;
			SetCurrentValue(OpacityProperty, original);
		}
	}

	private IReadOnlyList<FrameworkElement> GetNavigationItems(bool entering)
	{
		if (string.IsNullOrEmpty(AnimatedControl) || FindName(AnimatedControl) is not Panel navigation)
		{
			return new FrameworkElement[] { this };
		}

		var items = new List<FrameworkElement>(navigation.Children.Count);
		foreach (var child in navigation.Children.OfType<FrameworkElement>().ToArray())
		{
			var item = entering ? MyVirtualizingElement.TryInit(child) : child;
			if (item?.Visibility == Visibility.Visible)
			{
				items.Add(item);
			}
		}
		return items;
	}

	private void Transition(bool entering)
	{
		_originalHitTest ??= IsHitTestVisible;
		SetCurrentValue(IsHitTestVisibleProperty, entering && _originalHitTest.Value);

		var items = GetNavigationItems(entering);
		var steps = new List<ModAnimation.AniData>(items.Count * 2 + 1);
		int delay = 0;
		for (int index = 0; index < items.Count; index++)
		{
			var item = items[index];
			var motion = GetItemMotion(item, entering);
			if (motion.Scale != null)
			{
				double scale = entering ? 1 : 0.95;
				int time = entering ? 400 : 110;
				var ease = entering ? (ModAnimation.AniEase)ModAnimation.EaseOutBackWeak : ModAnimation.EaseInOutSmooth;
				steps.Add(ModAnimation.AaDoubleTo(motion.Scale, ScaleTransform.ScaleXProperty, scale, time, ease: ease));
				steps.Add(ModAnimation.AaDoubleTo(motion.Scale, ScaleTransform.ScaleYProperty, scale, time, ease: ease));
				steps.Add(ModAnimation.AaOpacityTo(item, entering ? motion.Opacity : 0, entering ? 100 : 80, entering ? 0 : 30));
				continue;
			}

			int itemDelay = entering ? delay : (int)Math.Round(70.0 * index / items.Count);
			steps.Add(ModAnimation.AaOpacityTo(item, entering ? motion.Opacity : 0,
				entering ? 100 : 50, itemDelay, ModAnimation.EaseOutWeak));
			if (entering)
			{
				// 初版将快速推进和带回弹的缓出叠加，保留当前位移作为起点。
				double remaining = -motion.Offset.X;
				steps.Add(ModAnimation.AaDouble(motion.Offset, TranslateTransform.XProperty, remaining * 0.2,
					200, itemDelay, ModAnimation.EaseOutFluentDefault));
				steps.Add(ModAnimation.AaDouble(motion.Offset, TranslateTransform.XProperty, remaining * 0.8,
					300, itemDelay, ModAnimation.EaseOutBackWeak));
			}
			else
			{
				steps.Add(ModAnimation.AaDoubleTo(motion.Offset, TranslateTransform.XProperty, -6, 50, itemDelay));
			}
			delay += Math.Max(15 - index, 7) * 2;
		}
		if (entering)
		{
			steps.Add(ModAnimation.AaCode(FinishTransition, After: true));
		}
		ModAnimation.AniStart(steps, AnimationName);
	}

	private ItemMotion GetItemMotion(FrameworkElement item, bool entering)
	{
		if (_itemsInMotion.TryGetValue(item, out var existing))
		{
			return existing;
		}

		var original = item.RenderTransform;
		var offset = new TranslateTransform(entering ? -25 : 0, 0);
		ScaleTransform scale = ReferenceEquals(this, item)
			? new ScaleTransform(entering ? 0.96 : 1, entering ? 0.96 : 1) : null;
		var group = new TransformGroup();
		if (original != null && original != Transform.Identity)
		{
			group.Children.Add(original);
		}
		group.Children.Add((Transform)scale ?? offset);
		var motion = new ItemMotion { OriginalTransform = original, Transform = group, Offset = offset, Scale = scale, Opacity = item.Opacity };
		_itemsInMotion.Add(item, motion);
		item.SetCurrentValue(RenderTransformProperty, group);
		if (entering)
		{
			item.SetCurrentValue(OpacityProperty, 0.0);
		}
		return motion;
	}

	internal void FinishTransition()
	{
		ModAnimation.AniStop(AnimationName);
		RestoreOpacityAfterLoaded();
		foreach (var pair in _itemsInMotion)
		{
			var item = pair.Key;
			var motion = pair.Value;
			if (ReferenceEquals(item.RenderTransform, motion.Transform))
			{
				item.SetCurrentValue(RenderTransformProperty, motion.OriginalTransform);
			}
			item.SetCurrentValue(OpacityProperty, motion.Opacity);
		}
		_itemsInMotion.Clear();
		if (_originalHitTest is bool original)
		{
			SetCurrentValue(IsHitTestVisibleProperty, original);
			_originalHitTest = null;
		}
	}
}
