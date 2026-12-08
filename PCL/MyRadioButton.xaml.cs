using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using CrystalNyaCore;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[ContentProperty("Inlines")]
[DesignerGenerated]
public partial class MyRadioButton : Border, IComponentConnector
{
	public delegate void CheckEventHandler(object sender, bool raiseByMouse);

	public enum ColorState
	{
		White,
		Highlight
	}

	public delegate void PreviewClickEventHandler(object sender, ModBase.RouteEventArgs e);

	public int Uuid;

	private double _LogoScale;

	private bool _Checked;

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(MyRadioButton), new PropertyMetadata((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender != null)
		{
			((MyRadioButton)sender).LabText.Text = Conversions.ToString(e.NewValue);
		}
	}));

	private ColorState _ColorType;

	private bool IsMouseDown;

	private const int AnimationTimeOfMouseIn = 90;

	private const int AnimationTimeOfMouseOut = 150;

	private const int AnimationTimeOfCheck = 120;

	public string Logo
	{
		get
		{
			return ShapeLogo.Data.ToString();
		}
		set
		{
			ShapeLogo.Data = (Geometry)new GeometryConverter().ConvertFromString(value);
		}
	}

	public double LogoScale
	{
		get
		{
			return _LogoScale;
		}
		set
		{
			_LogoScale = value;
			if (!Information.IsNothing(ShapeLogo))
			{
				ShapeLogo.RenderTransform = new ScaleTransform
				{
					ScaleX = LogoScale,
					ScaleY = LogoScale
				};
			}
		}
	}

	public bool Checked
	{
		get
		{
			return _Checked;
		}
		set
		{
			SetChecked(value, raiseByMouse: false, anime: true);
		}
	}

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

	public event CheckEventHandler Check;

	public event PreviewClickEventHandler PreviewClick;

	public MyRadioButton()
	{
		MouseLeftButtonUp += (object a0, MouseButtonEventArgs a1) =>
		{
			Radiobox_MouseUp();
		};
		MouseLeftButtonDown += (object a0, MouseButtonEventArgs a1) =>
		{
			Radiobox_MouseDown();
		};
		MouseLeave += (object a0, MouseEventArgs a1) =>
		{
			Radiobox_MouseLeave();
		};
		MouseEnter += RefreshColor;
		MouseLeave += RefreshColor;
		Loaded += RefreshColor;
		Uuid = ModBase.GetUuid();
		_LogoScale = 1.0;
		_Checked = false;
		_ColorType = ColorState.White;
		IsMouseDown = false;
		InitializeComponent();
		WireEvents();
	}

	public void SetChecked(bool value, bool raiseByMouse, bool anime)
	{
		try
		{
			bool flag = false;
			if (_Checked != value)
			{
				_Checked = value;
				flag = true;
			}
			if (Parent == null)
			{
				return;
			}
			List<MyRadioButton> list = new List<MyRadioButton>();
			int num = 0;
			foreach (object item in (IEnumerable)NewLateBinding.LateGet(Parent, null, "Children", new object[0], null, null, null))
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				if (objectValue is MyRadioButton)
				{
					list.Add((MyRadioButton)objectValue);
					if (Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "Checked", new object[0], null, null, null)))
					{
						num = checked(num + 1);
					}
				}
			}
			int num2 = num;
			if (num2 == 0)
			{
				list[0].Checked = true;
			}
			else if (num2 > 1)
			{
				if (Checked)
				{
					foreach (MyRadioButton item2 in list)
					{
						if (item2.Checked && !item2.Equals(this))
						{
							item2.Checked = false;
						}
					}
				}
				else
				{
					bool flag2 = false;
					foreach (MyRadioButton item3 in list)
					{
						if (item3.Checked)
						{
							if (flag2)
							{
								item3.Checked = false;
							}
							else
							{
								flag2 = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				RefreshColor(null, anime);
				if (Checked)
				{
					Check?.Invoke(this, raiseByMouse);
				}
				ModMain.RaiseCustomEvent(this);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "单选按钮勾选改变错误", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyRadioButton.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void Radiobox_MouseUp()
	{
		ScalePress(1.0);
		if (!Checked && IsMouseDown)
		{
			Logger.Info($"按下单选按钮：{Text}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyRadioButton.xaml.vb");
			IsMouseDown = false;
			ModBase.RouteEventArgs e = new ModBase.RouteEventArgs(RaiseByMouse: true);
			PreviewClick?.Invoke(this, e);
			if (!e.Handled)
			{
				SetChecked(value: true, raiseByMouse: true, anime: true);
			}
		}
	}

	private void Radiobox_MouseDown()
	{
		if (!Checked)
			ScalePress(0.97);
		{
			IsMouseDown = true;
			RefreshColor();
		}
	}

	private void Radiobox_MouseLeave()
	{
		IsMouseDown = false;
		ScalePress(1.0);
	}

	// 2.14：按下时轻微缩放（3%），松开/移出回弹，给导航按钮和单选按钮一点手感
	private void ScalePress(double Target)
	{
		try
		{
			if (!IsLoaded || ModAnimation.AniControlEnabled != 0 || double.IsNaN(Target))
			{
				return;
			}
			if (!(RenderTransform is ScaleTransform))
			{
				RenderTransform = new ScaleTransform(1.0, 1.0);
				RenderTransformOrigin = new Point(0.5, 0.5);
			}
			double current = ((ScaleTransform)RenderTransform).ScaleX;
			if (Math.Abs(Target - current) < 0.004)
			{
				return;
			}
			ModAnimation.AniStart(ModAnimation.AaScaleTransform(this, Target - current, 90, 0, ModAnimation.EaseOutWeak), "MyRadioButton Press " + Conversions.ToString(Uuid), RefreshTime: true);
		}
		catch
		{
		}
	}

	private void RefreshColor(object obj = null, object e = null)
	{
		try
		{
			if (IsLoaded && ModAnimation.AniControlEnabled == 0 && !false.Equals(RuntimeHelpers.GetObjectValue(e)))
			{
				// 动态颜色资源在控件移出视觉树期间可能暂时没有有效值。
				if (Background is not SolidColorBrush)
				{
					SetCurrentValue(BackgroundProperty, (SolidColorBrush)ModSecret.ColorSemiTransparent);
				}
				if (ShapeLogo.Fill is not SolidColorBrush)
				{
					ShapeLogo.SetCurrentValue(Shape.FillProperty, Brushes.White);
				}
				if (LabText.Foreground is not SolidColorBrush)
				{
					LabText.SetCurrentValue(TextBlock.ForegroundProperty, Brushes.White);
				}
				switch (ColorType)
				{
				case ColorState.White:
					if (Checked)
					{
						ModAnimation.AniStart(new ModAnimation.AniData[2]
						{
							ModAnimation.AaColor(ShapeLogo, Shape.FillProperty, "ColorBrush3", 120),
							ModAnimation.AaColor(LabText, TextBlock.ForegroundProperty, "ColorBrush3", 120)
						}, "MyRadioButton Checked " + Conversions.ToString(Uuid));
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, new ModBase.MyColor(255.0, 255.0, 255.0) - Background, 120), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					else if (IsMouseDown)
					{
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, new ModBase.MyColor(120.0, ModSecret.Color8) - Background, 60), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					else if (IsMouseOver)
					{
						ModAnimation.AniStart(new ModAnimation.AniData[2]
						{
							ModAnimation.AaColor(ShapeLogo, Shape.FillProperty, new ModBase.MyColor(255.0, 255.0, 255.0) - ShapeLogo.Fill, 90),
							ModAnimation.AaColor(LabText, TextBlock.ForegroundProperty, new ModBase.MyColor(255.0, 255.0, 255.0) - LabText.Foreground, 90)
						}, "MyRadioButton Checked " + Conversions.ToString(Uuid));
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, new ModBase.MyColor(50.0, ModSecret.Color8) - Background, 90), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					else
					{
						ModAnimation.AniStart(new ModAnimation.AniData[2]
						{
							ModAnimation.AaColor(ShapeLogo, Shape.FillProperty, new ModBase.MyColor(255.0, 255.0, 255.0) - ShapeLogo.Fill, 150),
							ModAnimation.AaColor(LabText, TextBlock.ForegroundProperty, new ModBase.MyColor(255.0, 255.0, 255.0) - LabText.Foreground, 150)
						}, "MyRadioButton Checked " + Conversions.ToString(Uuid));
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, ModSecret.ColorSemiTransparent - Background, 150), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					break;
				case ColorState.Highlight:
					if (Checked)
					{
						ModAnimation.AniStart(new ModAnimation.AniData[2]
						{
							ModAnimation.AaColor(ShapeLogo, Shape.FillProperty, new ModBase.MyColor(255.0, 255.0, 255.0) - ShapeLogo.Fill, 120),
							ModAnimation.AaColor(LabText, TextBlock.ForegroundProperty, new ModBase.MyColor(255.0, 255.0, 255.0) - LabText.Foreground, 120)
						}, "MyRadioButton Checked " + Conversions.ToString(Uuid));
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, "ColorBrush3", 120), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					else if (IsMouseDown)
					{
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, "ColorBrush6", 90), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					else if (IsMouseOver)
					{
						ModAnimation.AniStart(new ModAnimation.AniData[2]
						{
							ModAnimation.AaColor(ShapeLogo, Shape.FillProperty, "ColorBrush3", 90),
							ModAnimation.AaColor(LabText, TextBlock.ForegroundProperty, "ColorBrush3", 90)
						}, "MyRadioButton Checked " + Conversions.ToString(Uuid));
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, "ColorBrush7", 90), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					else
					{
						ModAnimation.AniStart(new ModAnimation.AniData[2]
						{
							ModAnimation.AaColor(ShapeLogo, Shape.FillProperty, "ColorBrush3", 150),
							ModAnimation.AaColor(LabText, TextBlock.ForegroundProperty, "ColorBrush3", 150)
						}, "MyRadioButton Checked " + Conversions.ToString(Uuid));
						ModAnimation.AniStart(ModAnimation.AaColor(this, Border.BackgroundProperty, ModSecret.ColorSemiTransparent - Background, 150), "MyRadioButton Color " + Conversions.ToString(Uuid));
					}
					break;
				}
				return;
			}
			ModAnimation.AniStop("MyRadioButton Checked " + Conversions.ToString(Uuid));
			ModAnimation.AniStop("MyRadioButton Color " + Conversions.ToString(Uuid));
			switch (ColorType)
			{
			case ColorState.White:
				if (Checked)
				{
					Background = new ModBase.MyColor(255.0, 255.0, 255.0);
					ShapeLogo.SetResourceReference(Shape.FillProperty, "ColorBrush3");
					LabText.SetResourceReference(TextBlock.ForegroundProperty, "ColorBrush3");
				}
				else
				{
					Background = ModSecret.ColorSemiTransparent;
					ShapeLogo.Fill = new ModBase.MyColor(255.0, 255.0, 255.0);
					LabText.Foreground = new ModBase.MyColor(255.0, 255.0, 255.0);
				}
				break;
			case ColorState.Highlight:
				if (Checked)
				{
					SetResourceReference(Border.BackgroundProperty, "ColorBrush3");
					ShapeLogo.Fill = new ModBase.MyColor(255.0, 255.0, 255.0);
					LabText.Foreground = new ModBase.MyColor(255.0, 255.0, 255.0);
				}
				else
				{
					Background = ModSecret.ColorSemiTransparent;
					ShapeLogo.SetResourceReference(Shape.FillProperty, "ColorBrush3");
					LabText.SetResourceReference(TextBlock.ForegroundProperty, "ColorBrush3");
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, "刷新单选按钮颜色出错", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyRadioButton.xaml.vb");
			ProjectData.ClearProjectError();
		}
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

