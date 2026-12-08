using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using CrystalNyaCore;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[StandardModule]
public sealed class ModAnimation
{
	public class AniGroupEntry
	{
		public List<AniData> Data;

		internal long QueuedAt;

		internal int PhaseStart;

		internal int PhaseEnd;

		public int Uuid;

		public AniGroupEntry()
		{
			Uuid = ModBase.GetUuid();
		}
	}

	public struct AniData
	{
		public AniType TypeMain;

		public AniTypeSub TypeSub;

		public int TimeTotal;

		public double TimeFinished;

		public double TimePercent;

		public bool IsAfter;

		public AniEase Ease;

		public object Obj;

		public object Value;

		public object ValueLast;

		internal bool Completed;

		public override string ToString()
		{
			return TypeMain.ToString() + " | " + Conversions.ToString(TimeFinished) + "/" + Conversions.ToString(TimeTotal) + "(" + Conversions.ToString(Math.Round(TimePercent * 100.0)) + "%)" + ((Obj == null) ? "" : (" | " + Obj.ToString() + "(" + Obj.GetType().Name + ")"));
		}
	}

	public enum AniType
	{
		Number,
		Color,
		Scale,
		TextAppear,
		Code,
		ScaleTransform,
		RotateTransform,
		TargetDouble
	}

	public enum AniTypeSub
	{
		X,
		Y,
		Width,
		Height,
		Opacity,
		Value,
		Radius,
		BorderThickness,
		StrokeThickness,
		TranslateX,
		TranslateY,
		Double,
		DoubleParam,
		GridLengthWidth
	}

	public enum AniEasePower
	{
		Weak = 2,
		Middle,
		Strong,
		ExtraStrong
	}

	public abstract class AniEase
	{
		public abstract double GetValue(double t);

		public virtual double GetDelta(double t1, double t0)
		{
			return GetValue(t1) - GetValue(t0);
		}
	}

	public class AniEaseInout : AniEase
	{
		private readonly AniEase EaseIn;

		private readonly AniEase EaseOut;

		private readonly double EaseInPercent;

		public AniEaseInout(AniEase EaseIn, AniEase EaseOut, double EaseInPercent = 0.5)
		{
			this.EaseIn = EaseIn;
			this.EaseOut = EaseOut;
			this.EaseInPercent = EaseInPercent;
		}

		public override double GetValue(double t)
		{
			if (t < EaseInPercent)
			{
				return EaseInPercent * EaseIn.GetValue(t / EaseInPercent);
			}
			return (1.0 - EaseInPercent) * EaseOut.GetValue((t - EaseInPercent) / (1.0 - EaseInPercent)) + EaseInPercent;
		}
	}

	public class AniEaseLinear : AniEase
	{
		public override double GetValue(double t)
		{
			return MathUtils.Clamp<double>(t, 0.0, 1.0);
		}

		public override double GetDelta(double t1, double t0)
		{
			return MathUtils.Clamp<double>(t1, 0.0, 1.0) - MathUtils.Clamp<double>(t0, 0.0, 1.0);
		}
	}

	public class AniEaseInFluent : AniEase
	{
		private readonly AniEasePower p;

		public AniEaseInFluent(AniEasePower Power = AniEasePower.Middle)
		{
			p = Power;
		}

		public override double GetValue(double t)
		{
			return Math.Pow(MathUtils.Clamp<double>(t, 0.0, 1.0), (double)p);
		}
	}

	public class AniEaseOutFluent : AniEase
	{
		private readonly AniEasePower p;

		public AniEaseOutFluent(AniEasePower Power = AniEasePower.Middle)
		{
			p = Power;
		}

		public override double GetValue(double t)
		{
			return 1.0 - Math.Pow(MathUtils.Clamp<double>(1.0 - t, 0.0, 1.0), (double)p);
		}
	}

	public class AniEaseInoutFluent : AniEase
	{
		private AniEaseInout Ease;

		public AniEaseInoutFluent(AniEasePower Power = AniEasePower.Middle, double Middle = 0.5)
		{
			Ease = new AniEaseInout(new AniEaseInFluent(Power), new AniEaseOutFluent(Power), Middle);
		}

		public override double GetValue(double t)
		{
			return Ease.GetValue(t);
		}
	}

	public class AniEaseOutFluentWithInitial : AniEase
	{
		private readonly double alpha;

		public AniEaseOutFluentWithInitial(double InitialPixelPerSecond, double TotalSecond, double TotalDistance)
		{
			double num = InitialPixelPerSecond * TotalSecond / TotalDistance;
			alpha = num - 1.0;
			if (alpha < 0.0)
			{
				alpha = 0.0;
			}
		}

		public override double GetValue(double percent)
		{
			double num = MathUtils.Clamp<double>(percent, 0.0, 1.0);
			if (alpha == 0.0)
			{
				return num;
			}
			return (alpha + 1.0) * num / (1.0 + alpha * num);
		}
	}

	public class AniEaseInBack : AniEase
	{
		private readonly double p;

		public AniEaseInBack(AniEasePower Power = AniEasePower.Middle)
		{
			p = 3.0 - (double)Power * 0.5;
		}

		public override double GetValue(double t)
		{
			t = MathUtils.Clamp<double>(t, 0.0, 1.0);
			return Math.Pow(t, p) * Math.Cos(4.71238898038469 * (1.0 - t));
		}
	}

	public class AniEaseOutBack : AniEase
	{
		private readonly double p;

		public AniEaseOutBack(AniEasePower Power = AniEasePower.Middle)
		{
			p = 3.0 - (double)Power * 0.5;
		}

		public override double GetValue(double t)
		{
			t = MathUtils.Clamp<double>(t, 0.0, 1.0);
			return 1.0 - Math.Pow(1.0 - t, p) * Math.Cos(4.71238898038469 * t);
		}
	}

	public class AniEaseInCar : AniEase
	{
		private AniEaseInout Ease;

		public AniEaseInCar(double Middle = 0.7, AniEasePower Power = AniEasePower.Middle)
		{
			Ease = new AniEaseInout(new AniEaseInBack(Power), new AniEaseOutFluent(Power), Middle);
		}

		public override double GetValue(double t)
		{
			return Ease.GetValue(t);
		}
	}

	public class AniEaseOutCar : AniEase
	{
		private AniEaseInout Ease;

		public AniEaseOutCar(double Middle = 0.3, AniEasePower Power = AniEasePower.Middle)
		{
			Ease = new AniEaseInout(new AniEaseInFluent(Power), new AniEaseOutBack(Power), Middle);
		}

		public override double GetValue(double t)
		{
			return Ease.GetValue(t);
		}
	}

	public class AniEaseInElastic : AniEase
	{
		private readonly int p;

		public AniEaseInElastic(AniEasePower Power = AniEasePower.Middle)
		{
			p = (int)checked(Power + 4);
		}

		public override double GetValue(double t)
		{
			t = MathUtils.Clamp<double>(t, 0.0, 1.0);
			return Math.Pow(t, (double)checked(p - 1) * 0.25) * Math.Cos(((double)p - 3.5) * Math.PI * Math.Pow(1.0 - t, 1.5));
		}
	}

	public class AniEaseOutElastic : AniEase
	{
		private readonly int p;

		public AniEaseOutElastic(AniEasePower Power = AniEasePower.Middle)
		{
			p = (int)checked(Power + 4);
		}

		public override double GetValue(double t)
		{
			t = 1.0 - MathUtils.Clamp<double>(t, 0.0, 1.0);
			return 1.0 - Math.Pow(t, (double)checked(p - 1) * 0.25) * Math.Cos(((double)p - 3.5) * Math.PI * Math.Pow(1.0 - t, 1.5));
		}
	}

	private static readonly Dictionary<string, AniGroupEntry> AniGroups = new();
	private static readonly List<KeyValuePair<string, AniGroupEntry>> FrameGroups = new(64);
	private static readonly ConditionalWeakTable<FrameworkElement, CacheEntry> AnimationCaches = new();

	private static DispatcherTimer _fallbackClock;
	private static bool _clockActive;
	private static bool _advancing;
	private static long _lastTick;
	private static long _lastRenderTick;
	private static TimeSpan? _renderStamp;
	private static long _fpsStart;
	private static int _renderFrames;
	private static int _aniControlEnabled;

	private sealed class CacheEntry
	{
		internal BitmapCache Cache;
		internal int Users;
	}

	public static long LastPageChangeTick;
	public static int AniCacheEnabled;
	public static bool AniRunning { get; private set; }
	public static int AniFPS { get; private set; }

	public static readonly AniEaseOutFluent EaseOutWeak = new(AniEasePower.Weak);
	public static readonly AniEaseOutBack EaseOutBackWeak = new(AniEasePower.Weak);
	public static readonly AniEaseOutFluent EaseOutFluentDefault = new();
	public static readonly AniEaseLinear EaseLinearDefault = new();
	public static readonly AniEase EaseInOutSmooth = new SmoothEase();

	private sealed class SmoothEase : AniEase
	{
		public override double GetValue(double t) => t * t * (3.0 - 2.0 * t);
	}

	public static double AniSpeed
	{
		get
		{
			int num = Settings.Get<int>("SystemDebugAnim");
			if (num < 30)
			{
				return MathUtils.Clamp<double>((double)num * 0.1 + 0.1, 0.1, 3.0);
			}
			return 200.0;
		}
	}

	public static int AniControlEnabled
	{
		get => Volatile.Read(ref _aniControlEnabled);
		set => Volatile.Write(ref _aniControlEnabled, value);
	}

	public static void AniDispose(MyCard Control, bool RemoveFromChildren, ParameterizedThreadStart CallBack = null)
	{
		if (Control.IsHitTestVisible)
		{
			Control.IsHitTestVisible = false;
			AniStart(new AniData[4]
			{
				AaScaleTransform(Control, -0.08, 200, 0, new AniEaseInFluent()),
				AaOpacity(Control, -1.0, 200, 0, new AniEaseOutFluent()),
				AaHeight(Control, 0.0 - Control.ActualHeight, 150, 100, new AniEaseOutFluent()),
				AaCode(() =>
				{
					if (RemoveFromChildren)
					{
						if (Control.Parent == null)
						{
							return;
						}
						object[] array3;
						bool[] array4;
						NewLateBinding.LateCall(NewLateBinding.LateGet(Control.Parent, null, "Children", new object[0], null, null, null), null, "Remove", array3 = new object[1] { Control }, null, null, array4 = new bool[1] { true }, IgnoreReturn: true);
						if (array4[0])
						{
							Control = (MyCard)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(MyCard));
						}
					}
					else
					{
						Control.Visibility = Visibility.Collapsed;
					}
					if (CallBack != null)
					{
						CallBack(Control);
					}
				}, 0, After: true)
			}, "MyCard Dispose " + Conversions.ToString(Control.Uuid));
			return;
		}
		if (RemoveFromChildren)
		{
			if (Control.Parent == null)
			{
				return;
			}
			object[] array;
			bool[] array2;
			NewLateBinding.LateCall(NewLateBinding.LateGet(Control.Parent, null, "Children", new object[0], null, null, null), null, "Remove", array = new object[1] { Control }, null, null, array2 = new bool[1] { true }, IgnoreReturn: true);
			if (array2[0])
			{
				Control = (MyCard)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(MyCard));
			}
		}
		else
		{
			Control.Visibility = Visibility.Collapsed;
		}
		if (CallBack != null)
		{
			CallBack(Control);
		}
	}

	public static void AniDispose(MyHint Control, bool RemoveFromChildren, ParameterizedThreadStart CallBack = null)
	{
		if (!Control.IsHitTestVisible)
		{
			return;
		}
		Control.IsHitTestVisible = false;
		AniStart(new AniData[4]
		{
			AaScaleTransform(Control, -0.08, 200, 0, new AniEaseInFluent()),
			AaOpacity(Control, -1.0, 200, 0, new AniEaseOutFluent()),
			AaHeight(Control, 0.0 - Control.ActualHeight, 150, 100, new AniEaseOutFluent()),
			AaCode(() =>
			{
				if (RemoveFromChildren)
				{
					object instance = NewLateBinding.LateGet(Control.Parent, null, "Children", new object[0], null, null, null);
					object[] array = new object[1] { Control };
					object[] array2 = array;
					bool[] array3 = new bool[1] { true };
					bool[] array4 = array3;
					NewLateBinding.LateCall(instance, null, "Remove", array, null, null, array3, IgnoreReturn: true);
					if (array4[0])
					{
						Control = (MyHint)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(MyHint));
					}
				}
				else
				{
					Control.Visibility = Visibility.Collapsed;
				}
				if (CallBack != null)
				{
					CallBack(Control);
				}
			}, 0, After: true)
		}, "MyCard Dispose " + Conversions.ToString(Control.Uuid));
	}

	public static void AniDispose(MyIconButton Control, bool RemoveFromChildren, ParameterizedThreadStart CallBack = null)
	{
		if (!Control.IsHitTestVisible)
		{
			return;
		}
		Control.IsHitTestVisible = false;
		AniStart(new AniData[2]
		{
			AaScaleTransform(Control, -1.5, 200, 0, new AniEaseInFluent()),
			AaCode(() =>
			{
				if (RemoveFromChildren)
				{
					object instance = NewLateBinding.LateGet(Control.Parent, null, "Children", new object[0], null, null, null);
					object[] array = new object[1] { Control };
					object[] array2 = array;
					bool[] array3 = new bool[1] { true };
					bool[] array4 = array3;
					NewLateBinding.LateCall(instance, null, "Remove", array, null, null, array3, IgnoreReturn: true);
					if (array4[0])
					{
						Control = (MyIconButton)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(MyIconButton));
					}
				}
				else
				{
					Control.Visibility = Visibility.Collapsed;
				}
				if (CallBack != null)
				{
					CallBack(Control);
				}
			}, 0, After: true)
		}, "MyIconButton Dispose " + Conversions.ToString(Control.Uuid));
	}

	public static AniData AaX(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.X,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaY(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.Y,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaWidth(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.Width,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaHeight(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.Height,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaOpacity(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.Opacity,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaValue(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.Value,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaRadius(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.Radius,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaBorderThickness(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.BorderThickness,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaStrokeThickness(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.StrokeThickness,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaGridLengthWidth(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.GridLengthWidth,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaDouble(object Obj, DependencyProperty Prop, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.Double,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = new object[3] { Obj, Prop, "" },
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaDouble(ParameterizedThreadStart Lambda, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.DoubleParam,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = Lambda,
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaColor(FrameworkElement Obj, DependencyProperty Prop, ModBase.MyColor Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Color,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = new object[3] { Obj, Prop, "" },
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay),
			ValueLast = new ModBase.MyColor(0.0, 0.0, 0.0, 0.0)
		};
	}

	public static AniData AaColor(FrameworkElement Obj, DependencyProperty Prop, string Res, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Color,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = new object[3] { Obj, Prop, Res },
			Value = new ModBase.MyColor(RuntimeHelpers.GetObjectValue(Obj.FindResource(Res))) - new ModBase.MyColor(RuntimeHelpers.GetObjectValue(Obj.GetValue(Prop))),
			IsAfter = After,
			TimeFinished = checked(-Delay),
			ValueLast = new ModBase.MyColor(0.0, 0.0, 0.0, 0.0)
		};
	}

	public static AniData AaScale(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false, bool Absolute = false)
	{
		ModBase.MyRect value = ((!Absolute) ? new ModBase.MyRect(Conversions.ToDouble(Operators.MultiplyObject(Operators.MultiplyObject(-0.5, NewLateBinding.LateGet(Obj, null, "ActualWidth", new object[0], null, null, null)), Value)), Conversions.ToDouble(Operators.MultiplyObject(Operators.MultiplyObject(-0.5, NewLateBinding.LateGet(Obj, null, "ActualHeight", new object[0], null, null, null)), Value)), Conversions.ToDouble(Operators.MultiplyObject(NewLateBinding.LateGet(Obj, null, "ActualWidth", new object[0], null, null, null), Value)), Conversions.ToDouble(Operators.MultiplyObject(NewLateBinding.LateGet(Obj, null, "ActualHeight", new object[0], null, null, null), Value))) : new ModBase.MyRect(-0.5 * Value, -0.5 * Value, Value, Value));
		return new AniData
		{
			TypeMain = AniType.Scale,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaTextAppear(object Obj, bool Hide = false, bool TimePerText = true, int Time = 70, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return checked(new AniData
		{
			TypeMain = AniType.TextAppear,
			Ease = (Ease ?? EaseLinearDefault),
			TimeTotal = (TimePerText ? (Time * ((Obj is TextBlock) ? NewLateBinding.LateGet(Obj, null, "Text", new object[0], null, null, null) : NewLateBinding.LateGet(Obj, null, "Context", new object[0], null, null, null).ToString()).ToString().Length) : Time),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = new object[2]
			{
				(Obj is TextBlock) ? NewLateBinding.LateGet(Obj, null, "Text", new object[0], null, null, null) : NewLateBinding.LateGet(Obj, null, "Context", new object[0], null, null, null).ToString(),
				Hide
			},
			IsAfter = After,
			TimeFinished = -Delay
		});
	}

	public static AniData AaCode(ThreadStart Code, int Delay = 0, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Code,
			TimeTotal = 1,
			Value = Code,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaScaleTransform(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.ScaleTransform,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaRotateTransform(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.RotateTransform,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaTranslateX(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.TranslateX,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static AniData AaTranslateY(object Obj, double Value, int Time = 400, int Delay = 0, AniEase Ease = null, bool After = false)
	{
		return new AniData
		{
			TypeMain = AniType.Number,
			TypeSub = AniTypeSub.TranslateY,
			TimeTotal = Time,
			Ease = (Ease ?? EaseLinearDefault),
			Obj = RuntimeHelpers.GetObjectValue(Obj),
			Value = Value,
			IsAfter = After,
			TimeFinished = checked(-Delay)
		};
	}

	public static List<AniData> AaStack(StackPanel Stack, int Time = 100, int Delay = 25)
	{
		List<AniData> list = new List<AniData>();
		int num = 0;
		foreach (object child in Stack.Children)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(child);
			NewLateBinding.LateSet(objectValue, null, "Opacity", new object[1] { 0 }, null, null);
			list.Add(AaOpacity(RuntimeHelpers.GetObjectValue(objectValue), 1.0, Time, num));
			num = checked(num + Delay);
		}
		return list;
	}

	// 从实际显示值开始，在动画被反向操作或替换时保留当前画面。
	public static AniData AaDoubleTo(DependencyObject target, DependencyProperty property, double value,
		int time = 180, int delay = 0, AniEase ease = null)
	{
		return new AniData
		{
			TypeMain = AniType.TargetDouble,
			TimeTotal = time,
			TimeFinished = -delay,
			Ease = ease ?? EaseOutWeak,
			Obj = (target, property),
			Value = value
		};
	}

	public static AniData AaOpacityTo(UIElement target, double opacity, int time = 160, int delay = 0, AniEase ease = null)
	{
		return AaDoubleTo(target, UIElement.OpacityProperty, MathUtils.Clamp(opacity, 0.0, 1.0), time, delay, ease);
	}

	internal static void ShowDialog(Grid dialog, RotateTransform rotation, TranslateTransform position, int id, bool warning)
	{
		// 键盘可能在 Loaded 前关闭弹窗，此时保留已排定的退场。
		if (dialog.ReadLocalValue(UIElement.IsHitTestVisibleProperty) is false)
		{
			return;
		}
		dialog.Opacity = 0;
		var host = ModMain.FrmMain?.PanMsg;
		if (host != null)
		{
			var tint = warning ? new ModBase.MyColor(140, 80, 0, 0) : new ModBase.MyColor(90, 0, 0, 0);
			AniStart(AaColor(host, Panel.BackgroundProperty, tint - host.Background, 200), "PanMsg Background");
		}
		AniStart(new[]
		{
			AaOpacityTo(dialog, 1, 120, 60, EaseLinearDefault),
			AaDoubleTo(position, TranslateTransform.YProperty, 0, 300, 60, EaseOutBackWeak),
			AaDoubleTo(rotation, RotateTransform.AngleProperty, 0, 300, 60, EaseOutWeak)
		}, "MyMsgBox " + id);
	}

	internal static void CloseDialog(Grid dialog, RotateTransform rotation, TranslateTransform position, int id)
	{
		dialog.IsHitTestVisible = false;
		var host = ModMain.FrmMain?.PanMsg;
		AniStart(new[]
		{
			AaCode(() =>
			{
				if (host != null && ModMain.WaitingMyMsgBox.IsEmpty)
				{
					AniStart(AaColor(host, Panel.BackgroundProperty, new ModBase.MyColor(0, 0, 0, 0) - host.Background,
						200, Ease: EaseOutWeak), "PanMsg Background");
				}
			}, 30),
			AaOpacityTo(dialog, 0, 80, 20, EaseLinearDefault),
			AaDoubleTo(position, TranslateTransform.YProperty, 20, 150, ease: EaseOutFluentDefault),
			AaDoubleTo(rotation, RotateTransform.AngleProperty, 6, 150, ease: new AniEaseInFluent(AniEasePower.Weak)),
			AaCode(() => (dialog.Parent as Panel)?.Children.Remove(dialog), After: true)
		}, "MyMsgBox " + id);
	}

	internal static void RefreshModSelectionBar(MyCard card, MyCard listCard, TranslateTransform offset,
		int count, ref int previousCount, string animationName)
	{
		int oldCount = previousCount;
		previousCount = count;
		bool shown = count > 0;
		listCard.Margin = new Thickness(0, 0, 0, shown ? 95 : 15);
		card.IsHitTestVisible = shown;
		if (AniControlEnabled != 0)
		{
			AniStop(animationName);
			card.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
			card.Opacity = shown ? 1 : 0;
			offset.Y = shown ? -25 : -10;
		}
		else if (count > oldCount)
		{
			card.Visibility = Visibility.Visible;
			AniStart(new[]
			{
				AaOpacityTo(card, 1, 60, ease: EaseLinearDefault),
				AaDoubleTo(offset, TranslateTransform.YProperty, -27, 120, ease: EaseOutWeak),
				AaDouble(offset, TranslateTransform.YProperty, 3, 150, 120, new AniEaseInoutFluent(AniEasePower.Weak)),
				AaDouble(offset, TranslateTransform.YProperty, -1, 90, 270, new AniEaseInoutFluent(AniEasePower.Weak))
			}, animationName);
		}
		else if (!shown && oldCount != 0)
		{
			AniStart(new[]
			{
				AaOpacityTo(card, 0, 90, ease: EaseLinearDefault),
				AaDoubleTo(offset, TranslateTransform.YProperty, -10, 90, ease: new AniEaseInFluent()),
				AaCode(() => card.Visibility = Visibility.Collapsed, After: true)
			}, animationName);
		}
	}

	public static void AniStart(IList AniGroup, string Name = "", bool RefreshTime = false)
	{
		var steps = new List<AniData>(AniGroup.Count);
		foreach (object item in AniGroup)
		{
			if (item is AniData step)
			{
				steps.Add(step);
			}
			else if (item is IEnumerable<AniData> batch)
			{
				steps.AddRange(batch);
			}
		}
		QueueGroup(steps, Name);
	}

	public static void AniStart(AniData AniGroup, string Name = "", bool RefreshTime = false)
	{
		QueueGroup(new List<AniData>(1) { AniGroup }, Name);
	}

	private static void QueueGroup(List<AniData> steps, string name)
	{
		var dispatcher = System.Windows.Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() => QueueGroup(steps, name)));
			return;
		}

		if (steps.Count == 0)
		{
			if (!string.IsNullOrEmpty(name))
			{
				AniStop(name);
			}
			return;
		}

		var group = new AniGroupEntry { Data = steps, QueuedAt = Stopwatch.GetTimestamp() };
		group.PhaseEnd = FindPhaseEnd(group);
		AniGroups[string.IsNullOrEmpty(name) ? Conversions.ToString(group.Uuid) : name] = group;
		EnsureClockRunning();
	}

	public static void AniCacheBegin(FrameworkElement Element)
	{
		if (Element == null)
		{
			return;
		}
		if (AnimationCaches.TryGetValue(Element, out var active))
		{
			active.Users++;
			return;
		}
		if (Element.CacheMode != null || Element.ActualWidth < 2 || Element.ActualHeight < 2)
		{
			return;
		}

		var cache = new BitmapCache(VisualTreeHelper.GetDpi(Element).DpiScaleX);
		Element.SetCurrentValue(UIElement.CacheModeProperty, cache);
		AnimationCaches.Add(Element, new CacheEntry { Cache = cache, Users = 1 });
		AniCacheEnabled++;
	}

	public static void AniCacheEnd(FrameworkElement Element)
	{
		if (Element == null || !AnimationCaches.TryGetValue(Element, out var active) || --active.Users > 0)
		{
			return;
		}
		AnimationCaches.Remove(Element);
		if (ReferenceEquals(Element.CacheMode, active.Cache))
		{
			Element.SetCurrentValue(UIElement.CacheModeProperty, null);
		}
		AniCacheEnabled--;
	}

	public static void AniStop(string Name)
	{
		var dispatcher = System.Windows.Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() => AniStop(Name)));
			return;
		}
		AniGroups.Remove(Name);
		StopClockIfIdle();
	}

	public static bool AniIsRun(string Name)
	{
		var dispatcher = System.Windows.Application.Current?.Dispatcher;
		return dispatcher != null && !dispatcher.CheckAccess()
			? dispatcher.Invoke(() => AniGroups.ContainsKey(Name))
			: AniGroups.ContainsKey(Name);
	}

	public static void AniStart()
	{
		ModBase.RunInUi(() =>
		{
			AniRunning = true;
			EnsureClockRunning();
		});
	}

	private static void EnsureClockRunning()
	{
		if (!AniRunning || _clockActive || AniGroups.Count == 0)
		{
			return;
		}
		_clockActive = true;
		_lastTick = _lastRenderTick = _fpsStart = Stopwatch.GetTimestamp();
		_renderFrames = 0;
		_renderStamp = null;
		CompositionTarget.Rendering += AniRenderingTick;
		if (_fallbackClock == null)
		{
			_fallbackClock = new DispatcherTimer(DispatcherPriority.Background)
			{
				Interval = TimeSpan.FromMilliseconds(40)
			};
			_fallbackClock.Tick += FallbackTick;
		}
		_fallbackClock.Start();
	}

	private static void StopClockIfIdle()
	{
		if (!_clockActive || _advancing || AniGroups.Count != 0)
		{
			return;
		}
		_clockActive = false;
		CompositionTarget.Rendering -= AniRenderingTick;
		_fallbackClock.Stop();
	}

	private static double Milliseconds(long ticks) => ticks * (1000.0 / Stopwatch.Frequency);

	private static void AniRenderingTick(object sender, EventArgs e)
	{
		// WPF can notify more than once for the same composition frame.
		if (e is RenderingEventArgs frame)
		{
			if (_renderStamp == frame.RenderingTime)
			{
				return;
			}
			_renderStamp = frame.RenderingTime;
		}

		long now = Stopwatch.GetTimestamp();
		_lastRenderTick = now;
		_renderFrames++;
		double measured = Milliseconds(now - _fpsStart);
		if (measured >= 1000)
		{
			AniFPS = (int)Math.Round(_renderFrames * 1000.0 / measured);
			_renderFrames = 0;
			_fpsStart = now;
		}
		AdvanceClock(now);
	}

	private static void FallbackTick(object sender, EventArgs e)
	{
		long now = Stopwatch.GetTimestamp();
		if (Milliseconds(now - _lastRenderTick) >= 100)
		{
			AniFPS = 0;
			_fpsStart = now;
			_renderFrames = 0;
			AdvanceClock(now);
		}
	}

	private static void AdvanceClock(long now)
	{
		double elapsed = Milliseconds(now - _lastTick);
		if (elapsed <= 0)
		{
			return;
		}
		_lastTick = now;
		// Limit the visible jump after a stall. Timer and render callbacks share this same clock.
		AdvanceAnimations(Math.Min(elapsed, 50.0), now);
	}

	public static void AniTimer(double DeltaTick)
	{
		AdvanceAnimations(DeltaTick, null);
	}

	private static void AdvanceAnimations(double elapsed, long? now)
	{
		if (_advancing || elapsed <= 0 || double.IsNaN(elapsed) || double.IsInfinity(elapsed))
		{
			return;
		}

		_advancing = true;
		try
		{
			double speed = now.HasValue ? AniSpeed : 1.0;
			FrameGroups.AddRange(AniGroups);
			foreach (var pair in FrameGroups)
			{
				if (!IsCurrentGroup(pair.Key, pair.Value))
				{
					continue;
				}
				double groupElapsed = now.HasValue ? Math.Min(elapsed, Milliseconds(now.Value - pair.Value.QueuedAt)) : elapsed;
				if (groupElapsed > 0)
				{
					AdvanceGroup(pair.Key, pair.Value, groupElapsed * speed);
				}
			}
		}
		finally
		{
			FrameGroups.Clear();
			_advancing = false;
			StopClockIfIdle();
		}
	}

	private static bool IsCurrentGroup(string name, AniGroupEntry group)
	{
		return AniGroups.TryGetValue(name, out var current) && ReferenceEquals(current, group);
	}

	private static int FindPhaseEnd(AniGroupEntry group)
	{
		int end = group.PhaseStart + 1;
		while (end < group.Data.Count && !group.Data[end].IsAfter)
		{
			end++;
		}
		return Math.Min(end, group.Data.Count);
	}

	private static void AdvanceGroup(string name, AniGroupEntry group, double elapsed)
	{
		while (group.PhaseStart < group.Data.Count)
		{
			double phaseTime = 0;
			for (int i = group.PhaseStart; i < group.PhaseEnd; i++)
			{
				var step = group.Data[i];
				if (step.Completed)
				{
					continue;
				}
				double remaining = Math.Max(0, step.TimeTotal - step.TimeFinished);
				phaseTime = Math.Max(phaseTime, remaining);
				// Snap to the endpoint so fractional ticks cannot skip a completion callback.
				step.TimeFinished = elapsed >= remaining ? step.TimeTotal : step.TimeFinished + elapsed;
				if (step.TimeFinished >= 0)
				{
					double progress = step.TimeTotal <= 0 ? 1.0 : Math.Min(step.TimeFinished / step.TimeTotal, 1.0);
					try
					{
						if (step.TypeMain == AniType.Code)
						{
							if (progress < 1.0)
							{
								group.Data[i] = step;
								continue;
							}
							((ThreadStart)step.Value)();
						}
						else
						{
							ApplyStep(ref step, progress);
						}
						step.Completed = progress >= 1.0;
					}
					catch (Exception ex)
					{
						Logger.Warn(ex, $"执行动画失败：{step}", (LogBehavior)0);
						step.Completed = true;
					}

					if (!IsCurrentGroup(name, group))
					{
						return;
					}
				}
				group.Data[i] = step;
			}
			if (elapsed < phaseTime)
			{
				return;
			}
			elapsed -= phaseTime;
			group.PhaseStart = group.PhaseEnd;
			group.PhaseEnd = FindPhaseEnd(group);
		}
		AniGroups.Remove(name);
	}

	private static void ApplyStep(ref AniData step, double progress)
	{
		double delta = (step.Ease ?? EaseLinearDefault).GetDelta(progress, step.TimePercent);
		switch (step.TypeMain)
		{
			case AniType.Number:
				ApplyNumber(step, (double)step.Value * delta);
				break;
			case AniType.Color:
				ApplyColor(ref step, delta, progress >= 1.0);
				break;
			case AniType.Scale:
				ApplyLayoutScale((FrameworkElement)step.Obj, (ModBase.MyRect)step.Value, delta);
				break;
			case AniType.ScaleTransform:
				var scale = GetTransform((FrameworkElement)step.Obj, () => new ScaleTransform(), centered: true);
				double change = (double)step.Value * delta;
				scale.ScaleX = Math.Max(0, scale.ScaleX + change);
				scale.ScaleY = Math.Max(0, scale.ScaleY + change);
				break;
			case AniType.RotateTransform:
				GetTransform((FrameworkElement)step.Obj, () => new RotateTransform(), centered: true).Angle += (double)step.Value * delta;
				break;
			case AniType.TargetDouble:
				var (target, property) = ((DependencyObject, DependencyProperty))step.Obj;
				double start = (double)(step.ValueLast ??= target.GetValue(property));
				double final = (double)step.Value;
				double value = progress >= 1.0 ? final : start + (final - start) * step.Ease.GetValue(progress);
				if (property == UIElement.OpacityProperty)
				{
					value = MathUtils.Clamp(value, 0.0, 1.0);
				}
				target.SetCurrentValue(property, value);
				break;
			case AniType.TextAppear:
				ApplyText(step, progress);
				break;
		}
		step.TimePercent = progress;
	}

	private static void ApplyNumber(AniData step, double amount)
	{
		if (amount == 0)
		{
			return;
		}
		switch (step.TypeSub)
		{
			case AniTypeSub.X:
			case AniTypeSub.Y:
				ApplyPosition((FrameworkElement)step.Obj, amount, step.TypeSub == AniTypeSub.X);
				break;
			case AniTypeSub.Opacity:
				var opacityTarget = (DependencyObject)step.Obj;
				var opacityProperty = opacityTarget is DropShadowEffect ? DropShadowEffect.OpacityProperty : UIElement.OpacityProperty;
				opacityTarget.SetCurrentValue(opacityProperty, MathUtils.Clamp((double)opacityTarget.GetValue(opacityProperty) + amount, 0.0, 1.0));
				break;
			case AniTypeSub.Width:
				var wide = (FrameworkElement)step.Obj;
				wide.SetCurrentValue(FrameworkElement.WidthProperty, AddSize(wide.Width, wide.ActualWidth, amount));
				break;
			case AniTypeSub.Height:
				var tall = (FrameworkElement)step.Obj;
				tall.SetCurrentValue(FrameworkElement.HeightProperty, AddSize(tall.Height, tall.ActualHeight, amount));
				break;
			case AniTypeSub.TranslateX:
				GetTransform((FrameworkElement)step.Obj, () => new TranslateTransform()).X += amount;
				break;
			case AniTypeSub.TranslateY:
				GetTransform((FrameworkElement)step.Obj, () => new TranslateTransform()).Y += amount;
				break;
			case AniTypeSub.Double:
				var args = (object[])step.Obj;
				var target = (DependencyObject)args[0];
				var property = (DependencyProperty)args[1];
				target.SetCurrentValue(property, (double)target.GetValue(property) + amount);
				break;
			case AniTypeSub.DoubleParam:
				((ParameterizedThreadStart)step.Obj)(amount);
				break;
			case AniTypeSub.GridLengthWidth:
				var column = (ColumnDefinition)step.Obj;
				column.SetCurrentValue(ColumnDefinition.WidthProperty, new GridLength(Math.Max(0, column.Width.Value + amount), GridUnitType.Star));
				break;
			case AniTypeSub.Value:
				AddLegacyProperty(step.Obj, "Value", amount);
				break;
			case AniTypeSub.Radius:
				AddLegacyProperty(step.Obj, "Radius", amount);
				break;
			case AniTypeSub.StrokeThickness:
				if (step.Obj is System.Windows.Shapes.Shape shape)
				{
					shape.SetCurrentValue(System.Windows.Shapes.Shape.StrokeThicknessProperty, Math.Max(0, shape.StrokeThickness + amount));
				}
				else
				{
					AddLegacyProperty(step.Obj, "StrokeThickness", amount, nonNegative: true);
				}
				break;
			case AniTypeSub.BorderThickness:
				var thickness = step.Obj is Border border ? border.BorderThickness
					: step.Obj is Control control ? control.BorderThickness
					: (Thickness)NewLateBinding.LateGet(step.Obj, null, "BorderThickness", Array.Empty<object>(), null, null, null);
				var result = new Thickness(Math.Max(0, thickness.Bottom + amount));
				if (step.Obj is Border element)
				{
					element.SetCurrentValue(Border.BorderThicknessProperty, result);
				}
				else if (step.Obj is Control controlElement)
				{
					controlElement.SetCurrentValue(Control.BorderThicknessProperty, result);
				}
				else
				{
					NewLateBinding.LateSet(step.Obj, null, "BorderThickness", new object[] { result }, null, null);
				}
				break;
		}
	}

	private static void AddLegacyProperty(object target, string property, double amount, bool nonNegative = false)
	{
		double value = Conversions.ToDouble(NewLateBinding.LateGet(target, null, property, Array.Empty<object>(), null, null, null)) + amount;
		NewLateBinding.LateSet(target, null, property, new object[] { nonNegative ? Math.Max(0, value) : value }, null, null);
	}

	private static void ApplyPosition(FrameworkElement element, double amount, bool horizontal)
	{
		if (element is Window window)
		{
			if (horizontal) window.Left += amount;
			else window.Top += amount;
			return;
		}
		Thickness margin = element.Margin;
		Thickness next = horizontal ? element.HorizontalAlignment switch
		{
			HorizontalAlignment.Left or HorizontalAlignment.Stretch => new Thickness(margin.Left + amount, margin.Top, margin.Right, margin.Bottom),
			HorizontalAlignment.Right => new Thickness(margin.Left, margin.Top, margin.Right - amount, margin.Bottom),
			_ => margin
		} : element.VerticalAlignment switch
		{
			VerticalAlignment.Top => new Thickness(margin.Left, margin.Top + amount, margin.Right, margin.Bottom),
			VerticalAlignment.Bottom => new Thickness(margin.Left, margin.Top, margin.Right, margin.Bottom - amount),
			_ => margin
		};
		if (next != margin)
		{
			element.SetCurrentValue(FrameworkElement.MarginProperty, next);
		}
	}

	private static double AddSize(double size, double actual, double amount) => Math.Max(0, (double.IsNaN(size) ? actual : size) + amount);

	private static void ApplyLayoutScale(FrameworkElement element, ModBase.MyRect change, double delta)
	{
		var m = element.Margin;
		element.SetCurrentValue(FrameworkElement.MarginProperty,
			new Thickness(m.Left + change.Left * delta, m.Top + change.Top * delta, m.Right + change.Left * delta, m.Bottom + change.Top * delta));
		element.SetCurrentValue(FrameworkElement.WidthProperty, AddSize(element.Width, element.ActualWidth, change.Width * delta));
		element.SetCurrentValue(FrameworkElement.HeightProperty, AddSize(element.Height, element.ActualHeight, change.Height * delta));
	}

	private static void ApplyColor(ref AniData step, double delta, bool finished)
	{
		var args = (object[])step.Obj;
		var target = (FrameworkElement)args[0];
		var property = (DependencyProperty)args[1];
		if (finished && args[2] is string key && key.Length > 0)
		{
			target.SetResourceReference(property, key);
			return;
		}
		if (delta == 0)
		{
			return;
		}
		var desired = new ModBase.MyColor(target.GetValue(property)) + (ModBase.MyColor)step.Value * delta + (ModBase.MyColor)step.ValueLast;
		target.SetCurrentValue(property, property.PropertyType == typeof(Color) ? (object)(Color)desired : (SolidColorBrush)desired);
		step.ValueLast = desired - new ModBase.MyColor(target.GetValue(property));
	}

	private static void ApplyText(AniData step, double progress)
	{
		var args = (object[])step.Value;
		string text = Conversions.ToString(args[0]);
		bool hide = (bool)args[1];
		double fraction = hide ? 1.0 - step.Ease.GetValue(progress) : step.Ease.GetValue(progress);
		int count = (int)MathUtils.Clamp(Math.Round(text.Length * fraction), 0, text.Length);
		if (count > 0 && count < text.Length && char.IsHighSurrogate(text[count - 1]))
		{
			count--;
		}
		string shown = text.Substring(0, count);
		if (step.Obj is TextBlock block)
		{
			block.SetCurrentValue(TextBlock.TextProperty, shown);
		}
		else
		{
			NewLateBinding.LateSet(step.Obj, null, "Context", new object[] { shown }, null, null);
		}
	}

	private static T GetTransform<T>(FrameworkElement element, Func<T> create, bool centered = false) where T : Transform
	{
		if (element.RenderTransform is T existing && !existing.IsFrozen)
		{
			return existing;
		}
		var transform = element.RenderTransform is T frozen ? (T)frozen.Clone() : create();
		if (centered && element.RenderTransformOrigin == default(Point))
		{
			element.SetCurrentValue(UIElement.RenderTransformOriginProperty, new Point(0.5, 0.5));
		}
		element.SetCurrentValue(UIElement.RenderTransformProperty, transform);
		return transform;
	}
}
