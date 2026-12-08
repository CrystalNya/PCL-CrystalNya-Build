using System.Diagnostics;
using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class MyLoading : Grid, IComponentConnector
{
	public delegate void IsErrorChangedEventHandler(object sender, bool isError);

	public delegate void StateChangedEventHandler(object sender, MyLoadingState newState, MyLoadingState oldState);

	public delegate void ClickEventHandler(object sender, MouseButtonEventArgs e);

	public enum MyLoadingState
	{
		Unloaded = -1,
		Run,
		Stop,
		Error
	}

	private int Uuid;

	public static readonly DependencyProperty ForegroundProperty = DependencyProperty.Register("Foreground", typeof(SolidColorBrush), typeof(MyLoading));

	private string _Text;

	private string _TextError;

	private bool IsLooping;

	private bool ErrorAnimationWaiting;

	private bool IsMouseDown;

	public bool AutoRun { get; set; }

	public SolidColorBrush Foreground
	{
		get
		{
			return (SolidColorBrush)GetValue(ForegroundProperty);
		}
		set
		{
			SetValue(ForegroundProperty, value);
		}
	}

	private bool _ShowProgress { get; set; }

	public bool ShowProgress
	{
		get
		{
			return _ShowProgress;
		}
		set
		{
			if (_ShowProgress != value)
			{
				_ShowProgress = value;
				RefreshText();
			}
		}
	}

	public string Text
	{
		get
		{
			return _Text;
		}
		set
		{
			_Text = value;
			RefreshText();
		}
	}

	public string TextError
	{
		get
		{
			return _TextError;
		}
		set
		{
			_TextError = value;
			RefreshText();
		}
	}

	public bool TextErrorInherit { get; set; }

	private ILoadingTrigger _State;

	public ILoadingTrigger State
	{
		get
		{
			InitState();
			return _State;
		}
		set
		{
			_State = value;
			RefreshState();
		}
	}

	private MyLoadingState _OuterState { get; set; }

	private MyLoadingState OuterState
	{
		get
		{
			return _OuterState;
		}
		set
		{
			if (_OuterState != value)
			{
				MyLoadingState outerState = _OuterState;
				_OuterState = value;
				StateChanged?.Invoke(this, value, outerState);
				if (outerState == MyLoadingState.Error != (value == MyLoadingState.Error))
				{
					IsErrorChanged?.Invoke(this, value == MyLoadingState.Error);
				}
			}
		}
	}

	private MyLoadingState _InnerState { get; set; }

	private MyLoadingState InnerState
	{
		get
		{
			return _InnerState;
		}
		set
		{
			if (_InnerState != value)
			{
				MyLoadingState innerState = _InnerState;
				_InnerState = value;
				AniLoop();
				if (innerState == MyLoadingState.Error != (value == MyLoadingState.Error))
				{
					ErrorAnimation(this, value == MyLoadingState.Error);
				}
			}
		}
	}

	public bool HasAnimation { get; set; }

	// 2.14 特性：停止状态下也继续播镐子动画（启动按钮的「已启动游戏」要保持挥镐）
	public bool LoopWhenStopped { get; set; }

	public event IsErrorChangedEventHandler IsErrorChanged;

	public event StateChangedEventHandler StateChanged;

	public event ClickEventHandler Click;

	public MyLoading()
	{
		IsErrorChanged += (object a0, bool a1) =>
		{
			RefreshText();
		};
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			RefreshText();
		};
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			InitState();
		};
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			RefreshState();
		};
		Unloaded += (object a0, RoutedEventArgs a1) =>
		{
			RefreshState();
		};
		MouseLeftButtonUp += Button_MouseUp;
		MouseLeftButtonDown += Button_MouseDown;
		MouseLeave += Button_MouseLeave;
		MouseLeftButtonUp += Button_MouseLeave;
		AutoRun = true;
		Uuid = ModBase.GetUuid();
		_ShowProgress = false;
		_Text = "加载中";
		_TextError = "加载失败";
		TextErrorInherit = true;
		_OuterState = MyLoadingState.Unloaded;
		_InnerState = MyLoadingState.Unloaded;
		HasAnimation = true;
		IsLooping = false;
		ErrorAnimationWaiting = false;
		IsMouseDown = false;
		InitializeComponent();
		// 2.14：Win11 圆环用代码创建（自定义元素放在 XAML 里会参与布局推算，直接挂到 Canvas 宿主上更可控）
		RingSpinner = new ArcRing();
		RingSpinner.Width = 40.0;
		RingSpinner.Height = 40.0;
		RingSpinner.SetBinding(ArcRing.RingStrokeProperty, new System.Windows.Data.Binding("Foreground") { Source = this });
		PanSpinner.Children.Add(RingSpinner);
		WireEvents();
		SetResourceReference(ForegroundProperty, "ColorBrush3");
	}

	private void RefreshText()
	{
		ModBase.RunInUi(() =>
		{
			if (InnerState == MyLoadingState.Error)
			{
				if (TextErrorInherit && State.IsLoader)
				{
					Exception ex = (Exception)NewLateBinding.LateGet(State, null, "Error", new object[0], null, null, null);
					if (ex == null)
					{
						LabText.Text = "未知错误";
					}
					else
					{
						LabText.Text = ExceptionExtensions.GetDisplay(ex, false);
					}
				}
				else
				{
					LabText.Text = TextError;
				}
			}
			else if (ShowProgress && State.IsLoader)
			{
				LabText.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Text + " - ", NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Operators.MultiplyObject(NewLateBinding.LateGet(State, null, "Progress", new object[0], null, null, null), 100) }, null, null, null)), "%"));
			}
			else
			{
				LabText.Text = Text;
			}
		});
	}

	private void InitState()
	{
		if (_State == null)
		{
			_State = new MyLoadingStateSimulator();
			if (AutoRun)
			{
				_State.LoadingState = MyLoadingState.Run;
			}
		}
	}

	private void RefreshState()
	{
		if (_State.LoadingState == MyLoadingState.Run && !IsLoaded)
		{
			InnerState = MyLoadingState.Stop;
		}
		InnerState = _State.LoadingState;
		OuterState = _State.LoadingState;
		AniLoop();
	}

	private void AniLoop()
	{
		// 2.14：加载动画换成 Windows 11 的 ProgressRing。
		// 运行中：圆环按 Win11 关键帧旋转；停止/等待（LoopWhenStopped）：只显示静态圆环，保持原来的“有个图标在那儿”的观感；
		// 出错：隐藏圆环，交给 PathError 的红叉动画。
		if (!IsLoaded || !HasAnimation || ModAnimation.AniSpeed > 10.0 || InnerState == MyLoadingState.Error)
		{
			HideSpinner();
			return;
		}
		bool shouldRotate = true;
		ShowSpinner(shouldRotate);
	}

	private void ShowSpinner(bool Rotate)
	{
		PanSpinner.Visibility = Visibility.Visible;
		if (!Rotate)
		{
			StopSpinnerTick();
			return;
		}
		if (IsSpinning)
		{
			return;
		}
		IsSpinning = true;
		// 用真实时间驱动 Phase：ArcRing 内部按 2 秒周期算弧长、按累计时间算旋转角，
		// 这样循环衔接处角度连续（用 RepeatBehavior.Forever 的动画会每 2 秒把时间重置，导致跳角）。
		SpinnerClock = Stopwatch.StartNew();
		SpinnerTick = delegate
		{
			RingSpinner.Phase = SpinnerClock.Elapsed.TotalSeconds;
		};
		CompositionTarget.Rendering += SpinnerTick;
	}

	private void HideSpinner()
	{
		StopSpinnerTick();
		PanSpinner.Visibility = Visibility.Collapsed;
	}

	private void StopSpinnerTick()
	{
		if (SpinnerTick != null)
		{
			CompositionTarget.Rendering -= SpinnerTick;
			SpinnerTick = null;
		}
		SpinnerClock = null;
		IsSpinning = false;
	}

	private bool IsSpinning;

	private Stopwatch SpinnerClock;


	private EventHandler SpinnerTick;

	private ArcRing RingSpinner;

	private void ErrorAnimation(object sender, bool isError)
	{
		if (isError)
		{
			int num = (ErrorAnimationWaiting ? 400 : 0);
			ModAnimation.AniStart(checked(new ModAnimation.AniData[3]
			{
				ModAnimation.AaColor(PanBack, ForegroundProperty, "ColorBrushRedLight", 300),
				ModAnimation.AaOpacity(PathError, 1.0 - PathError.Opacity, 100, 300 + num),
				ModAnimation.AaScaleTransform(PathError, 1.0 - ((ScaleTransform)PathError.RenderTransform).ScaleX, 400, 300 + num, new ModAnimation.AniEaseOutBack())
			}), "MyLoader Error " + Conversions.ToString(Uuid));
		}
		else
		{
			ModAnimation.AniStart(new ModAnimation.AniData[3]
			{
				ModAnimation.AaOpacity(PathError, 0.0 - PathError.Opacity, 100),
				ModAnimation.AaScaleTransform(PathError, 0.5 - ((ScaleTransform)PathError.RenderTransform).ScaleX, 200),
				ModAnimation.AaColor(PanBack, ForegroundProperty, "ColorBrush3", 300)
			}, "MyLoader Error " + Conversions.ToString(Uuid));
		}
	}

	private void Button_MouseUp(object sender, MouseButtonEventArgs e)
	{
		Click?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void Button_MouseDown(object sender, MouseButtonEventArgs e)
	{
		IsMouseDown = true;
	}

	private void Button_MouseLeave(object sender, object e)
	{
		IsMouseDown = false;
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (_State != null)
		{
			ILoadingTrigger.ProgressChangedEventHandler obj = (double a0, double a1) =>
			{
				RefreshText();
			};
			_State.ProgressChanged += obj;
			ILoadingTrigger.LoadingStateChangedEventHandler obj2 = (MyLoadingState a0, MyLoadingState a1) =>
			{
				RefreshState();
			};
			_State.LoadingStateChanged += obj2;;
		}
	}
}

