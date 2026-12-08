using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[ContentProperty("Inlines")]
[DesignerGenerated]
public partial class MyButton : Border, IComponentConnector
{
	public delegate void ClickEventHandler(object sender, MouseButtonEventArgs e);

	public enum ColorState
	{
		Normal,
		Highlight,
		Red
	}

	public int Uuid;

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(MyButton), new PropertyMetadata((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender != null)
		{
			((MyButton)sender).LabText.Text = Conversions.ToString(e.NewValue);
		}
	}));

	private ColorState _ColorType;

	public new static readonly DependencyProperty PaddingProperty = DependencyProperty.Register("Padding", typeof(Thickness), typeof(MyButton), new PropertyMetadata((DependencyObject a0, DependencyPropertyChangedEventArgs a1) =>
	{
		((VB_0024AnonymousDelegate_8<MyButton, DependencyPropertyChangedEventArgs>)((MyButton sender, DependencyPropertyChangedEventArgs e) =>
		{
			if (sender != null)
			{
				Border panFore = sender.PanFore;
				object newValue = e.NewValue;
				panFore.Padding = ((newValue != null) ? ((Thickness)newValue) : default(Thickness));
			}
		}))((MyButton)a0, a1);
	}));

	private const int AnimationColorIn = 100;

	private const int AnimationColorOut = 200;

	private bool IsMouseDown;

	public InlineCollection Inlines => LabText.Inlines;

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

	public Thickness TextPadding
	{
		get
		{
			return LabText.Padding;
		}
		set
		{
			LabText.Padding = value;
		}
	}

	public ColorState ColorType
	{
		get
		{
			return _ColorType;
		}
		set
		{
			_ColorType = value;
			RefreshColor();
		}
	}

	public new Thickness Padding
	{
		get
		{
			return PanFore.Padding;
		}
		set
		{
			PanFore.Padding = value;
		}
	}

	public Transform RealRenderTransform
	{
		get
		{
			return PanFore.RenderTransform;
		}
		set
		{
			PanFore.RenderTransform = value;
		}
	}

	public event ClickEventHandler Click;

	public MyButton()
	{
		MouseEnter += RefreshColor;
		MouseLeave += RefreshColor;
		Loaded += RefreshColor;
		IsEnabledChanged += (object a0, DependencyPropertyChangedEventArgs a1) =>
		{
			RefreshColor(RuntimeHelpers.GetObjectValue(a0), a1);
		};
		MouseLeftButtonUp += Button_MouseUp;
		MouseLeftButtonDown += Button_MouseDown;
		MouseLeave += (object a0, MouseEventArgs a1) =>
		{
			Button_MouseLeave();
		};
		Uuid = ModBase.GetUuid();
		_ColorType = ColorState.Normal;
		IsMouseDown = false;
		InitializeComponent();
		WireEvents();
	}

	private void RefreshColor(object obj = null, object e = null)
	{
		try
		{
			string outline = ColorType switch
			{
				_ when !IsEnabled => "ColorBrushGray4",
				ColorState.Red => IsMouseOver ? "ColorBrushRedLight" : "ColorBrushRedDark",
				_ when IsMouseOver => "ColorBrush3",
				ColorState.Highlight => "ColorBrush2",
				_ => "ColorBrush1"
			};
			string fill = ColorType switch
			{
				_ when !IsEnabled => "ColorBrushGray8",
				ColorState.Red => IsMouseOver ? "ColorBrushRedBack" : "ColorBrushHalfWhite",
				ColorState.Highlight => IsMouseOver ? "ColorBrush6" : "ColorBrush8",
				_ => IsMouseOver ? "ColorBrush7" : "ColorBrushHalfWhite"
			};

			string animation = "MyButton Color " + Conversions.ToString(Uuid);
			if (IsLoaded && ModAnimation.AniControlEnabled == 0)
			{
				int duration = IsMouseOver ? AnimationColorIn : AnimationColorOut;
				ModAnimation.AniStart(new[]
				{
					ModAnimation.AaColor(PanFore, Border.BorderBrushProperty, outline, duration),
					ModAnimation.AaColor(PanFore, Border.BackgroundProperty, fill, duration)
				}, animation);
			}
			else
			{
				ModAnimation.AniStop(animation);
				PanFore.SetResourceReference(Border.BorderBrushProperty, outline);
				PanFore.SetResourceReference(Border.BackgroundProperty, fill);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, "刷新按钮颜色出错", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyButton.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void Button_MouseUp(object sender, MouseButtonEventArgs e)
	{
		if (IsMouseDown && IsEnabled)
		{
			Button_MouseUp();
			InvokeClick(sender, e);
		}
	}

	private void Button_KeyDown(object sender, KeyEventArgs e)
	{
		if (!IsEnabled || !IsKeyboardFocused || (e.Key != Key.Space && e.Key != Key.Enter) ||
			Keyboard.Modifiers != ModifierKeys.None)
		{
			return;
		}
		e.Handled = true;
		if (!e.IsRepeat)
		{
			InvokeClick(sender, new MouseButtonEventArgs(Mouse.PrimaryDevice, e.Timestamp, MouseButton.Left)
			{
				RoutedEvent = MouseLeftButtonUpEvent,
				Source = this
			});
		}
	}

	private void InvokeClick(object sender, MouseButtonEventArgs e)
	{
		Logger.Info($"按下按钮：{Text}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyButton.xaml.vb");
		Click?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
		ModMain.RaiseCustomEvent(this);
	}

	private void Button_MouseDown(object sender, MouseButtonEventArgs e)
	{
		IsMouseDown = true;
		Focus();
		AnimatePress(0.965, 85);
	}

	private void Button_MouseUp()
	{
		if (IsMouseDown)
		{
			IsMouseDown = false;
			AnimatePress(1, 155);
		}
	}

	private void Button_MouseLeave()
	{
		Button_MouseUp();
	}

	private void AnimatePress(double scale, int time)
	{
		var transform = (ScaleTransform)PanFore.RenderTransform;
		ModAnimation.AniStart(new[]
		{
			ModAnimation.AaDoubleTo(transform, ScaleTransform.ScaleXProperty, scale, time),
			ModAnimation.AaDoubleTo(transform, ScaleTransform.ScaleYProperty, scale, time)
		}, "MyButton Scale " + Uuid);
	}

	[CompilerGenerated]
	private void WireEvents()
	{
		if (PCL.My.MyProject.IsDesignMode)
		{
			return;
		}
	}

}

