using System;
using System.Windows;
using System.Windows.Controls;

namespace PCL;

public sealed class SidebarViewport : Decorator
{
	protected override Size MeasureOverride(Size availableSize)
	{
		if (Child == null)
		{
			return default;
		}
		Child.Measure(new Size(double.PositiveInfinity, availableSize.Height));
		return new Size(Math.Min(Child.DesiredSize.Width, availableSize.Width), Child.DesiredSize.Height);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		Child?.Arrange(new Rect(0, 0, Child.DesiredSize.Width, finalSize.Height));
		return finalSize;
	}
}
