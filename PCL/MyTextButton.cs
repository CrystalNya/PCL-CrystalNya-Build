using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

public class MyTextButton : Label
{
	public delegate void ClickEventHandler(object sender, EventArgs e);

	public int Uuid;

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
		nameof(Text), typeof(string), typeof(MyTextButton),
		new PropertyMetadata("", (sender, e) => ((MyTextButton)sender).RefreshText((string)e.NewValue)));

	public static readonly DependencyProperty TextOpacityProperty = DependencyProperty.Register(
		nameof(TextOpacity), typeof(double), typeof(MyTextButton), new PropertyMetadata(1.0));

	public bool IsMouseDown;

	private const int AnimationTimeIn = 100;

	private const int AnimationTimeOut = 200;

	private string ColorName;

	public string Text
	{
		get
		{
			return Conversions.ToString(GetValue(TextProperty));
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public double TextOpacity
	{
		get => (double)GetValue(TextOpacityProperty);
		set => SetValue(TextOpacityProperty, value);
	}

	private void RefreshText(string text)
	{
		string animation = "MyTextButton Text " + Uuid;
		if (!IsLoaded || ModAnimation.AniControlEnabled != 0)
		{
			ModAnimation.AniStop(animation);
			SetCurrentValue(ContentProperty, text);
			SetCurrentValue(TextOpacityProperty, 1.0);
			return;
		}

		// 页面动画控制按钮整体的透明度，文字切换仅影响模板中的文字。
		ModAnimation.AniStart(new[]
		{
			ModAnimation.AaDoubleTo(this, TextOpacityProperty, 0, 50, ease: ModAnimation.EaseLinearDefault),
			ModAnimation.AaCode(() => SetCurrentValue(ContentProperty, text), After: true),
			ModAnimation.AaDoubleTo(this, TextOpacityProperty, 1, 170, ease: ModAnimation.EaseLinearDefault)
		}, animation);
	}

	public event ClickEventHandler Click;

	public MyTextButton()
	{
		PreviewMouseLeftButtonDown += MyTextButton_MouseLeftButtonDown;
		MouseLeave += (object a0, MouseEventArgs a1) =>
		{
			MyTextButton_MouseLeave();
		};
		PreviewMouseLeftButtonUp += MyTextButton_MouseLeftButtonUp;
		MouseEnter += (object a0, MouseEventArgs a1) =>
		{
			RefreshColor();
		};
		MouseLeave += (object a0, MouseEventArgs a1) =>
		{
			RefreshColor();
		};
		IsEnabledChanged += (object a0, DependencyPropertyChangedEventArgs a1) =>
		{
			RefreshColor();
		};
		MouseLeftButtonDown += (object a0, MouseButtonEventArgs a1) =>
		{
			RefreshColor();
		};
		MouseLeftButtonUp += (object a0, MouseButtonEventArgs a1) =>
		{
			RefreshColor();
		};
		Uuid = ModBase.GetUuid();
		IsMouseDown = false;
		SetResourceReference(Control.ForegroundProperty, "ColorBrush1");
		Background = ModSecret.ColorSemiTransparent;
	}

	private void MyTextButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		IsMouseDown = true;
		e.Handled = true;
	}

	private void MyTextButton_MouseLeave()
	{
		IsMouseDown = false;
	}

	private void MyTextButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (IsMouseDown)
		{
			IsMouseDown = false;
			Logger.Info($"按下文本按钮：{Text}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyTextButton.vb");
			Click?.Invoke(this, null);
			ModMain.RaiseCustomEvent(this);
			e.Handled = true;
		}
	}

	private void RefreshColor()
	{
		string text;
		int time;
		if (IsMouseDown)
		{
			text = "ColorBrush4";
			time = 30;
		}
		else if (IsMouseOver)
		{
			text = "ColorBrush3";
			time = 100;
		}
		else
		{
			text = "ColorBrush1";
			time = 200;
		}
		if (Operators.CompareString(ColorName, text, TextCompare: false) != 0)
		{
			ColorName = text;
			if (IsLoaded && ModAnimation.AniControlEnabled == 0)
			{
				ModAnimation.AniStart(ModAnimation.AaColor(this, Control.ForegroundProperty, text, time), "MyTextButton Color " + Conversions.ToString(Uuid));
				return;
			}
			ModAnimation.AniStop("MyTextButton Color " + Conversions.ToString(Uuid));
			SetResourceReference(Control.ForegroundProperty, text);
		}
	}
}
