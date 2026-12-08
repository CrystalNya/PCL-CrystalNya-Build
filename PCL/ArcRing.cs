using System;
using System.Windows;
using System.Windows.Media;

namespace PCL;

// Windows 11 ProgressRing（不确定进度）的 WPF 实现
// 尺寸比例取自 microsoft-ui-xaml 的 ProgressRingIndeterminate：舞台 80×80、半径 35、描边 7.5、圆头端点
// 动效（观感对齐 Windows 11，且循环处无跳变）：
//   * 圆弧以自身中点为轴对称伸缩：变长时两头张开，缩短时两头向中间收
//   * 中点恒速旋转，一圈 2 秒 = 3 圈（540°/s = 1080° ≡ 0 mod 360），每轮回到同一角度，
//     因此每轮都从最低点（6 点钟）开始，弧长归零的位置就是下一轮张开的位置 → 不会闪、不会跳
//   * 不绘制背景底环（按需求去掉）
// 性能：弧长几何按 0.75° 预生成并 Freeze，绘制时零分配
public sealed class ArcRing : FrameworkElement
{
	private const double Center = 20.0;
	private const double Radius = 17.5;
	private const double Thickness = 3.75;
	private const double SweepStep = 0.75;
	private const int SweepCount = 241;   // 0 .. 180°

	private static PathGeometry[] _Sweeps;
	private static readonly object _SweepsLock = new object();

	private readonly RotateTransform _Rotation = new RotateTransform(0.0);
	private Pen _ArcPen;
	private Color _PenColor = Colors.Transparent;

	public static readonly DependencyProperty PhaseProperty = DependencyProperty.Register(
		"Phase", typeof(double), typeof(ArcRing),
		new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty RingStrokeProperty = DependencyProperty.Register(
		"RingStroke", typeof(Brush), typeof(ArcRing),
		new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

	public ArcRing()
	{
		RenderTransform = _Rotation;
		RenderTransformOrigin = new Point(0.5, 0.5);
	}

	// Phase = 累计秒数（不是周期内的相位），旋转角由它连续累加
	public double Phase
	{
		get { return (double)GetValue(PhaseProperty); }
		set { SetValue(PhaseProperty, value); }
	}

	public Brush RingStroke
	{
		get { return (Brush)GetValue(RingStrokeProperty); }
		set { SetValue(RingStrokeProperty, value); }
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		return new Size(40.0, 40.0);
	}

	protected override void OnRender(DrawingContext dc)
	{
		Color color = Colors.White;
		SolidColorBrush brush = RingStroke as SolidColorBrush;
		if (brush != null)
		{
			color = brush.Color;
		}

		if (_ArcPen == null || color != _PenColor)
		{
			_PenColor = color;
			SolidColorBrush arcBrush = new SolidColorBrush(color);
			arcBrush.Freeze();
			_ArcPen = new Pen(arcBrush, Thickness);
			_ArcPen.StartLineCap = PenLineCap.Round;
			_ArcPen.EndLineCap = PenLineCap.Round;
			_ArcPen.Freeze();
		}

		double seconds = Phase;
		double cycle = seconds % 2.0;
		if (cycle < 0.0)
		{
			cycle += 2.0;
		}

		// 一轮 3 圈：每轮结束回到同一角度，循环处无跳变
		_Rotation.Angle = 180.0 + 540.0 * seconds;

		double sweep = (cycle < 1.0) ? (180.0 * cycle) : (180.0 * (2.0 - cycle));
		int index = (int)Math.Round(sweep / SweepStep);
		if (index <= 0)
		{
			return;
		}
		if (index >= SweepCount)
		{
			index = SweepCount - 1;
		}

		PathGeometry geometry = GetSweeps()[index];
		if (geometry != null)
		{
			dc.DrawGeometry(null, _ArcPen, geometry);
		}
	}

	private static PathGeometry[] GetSweeps()
	{
		if (_Sweeps != null)
		{
			return _Sweeps;
		}
		lock (_SweepsLock)
		{
			if (_Sweeps != null)
			{
				return _Sweeps;
			}
			PathGeometry[] result = new PathGeometry[SweepCount];
			for (int i = 1; i < SweepCount; i++)
			{
				double sweep = i * SweepStep;
				// 以 12 点方向（-90°）为弧的中点，旋转角再把中点挪到目标方向
				result[i] = MakeArc(-90.0 - sweep / 2.0, sweep);
			}
			_Sweeps = result;
			return _Sweeps;
		}
	}

	private static PathGeometry MakeArc(double startAngle, double sweep)
	{
		double startRad = startAngle * Math.PI / 180.0;
		double endRad = (startAngle + sweep) * Math.PI / 180.0;

		PathFigure figure = new PathFigure();
		figure.StartPoint = new Point(Center + Radius * Math.Cos(startRad), Center + Radius * Math.Sin(startRad));
		figure.IsClosed = false;

		ArcSegment segment = new ArcSegment();
		segment.Point = new Point(Center + Radius * Math.Cos(endRad), Center + Radius * Math.Sin(endRad));
		segment.Size = new Size(Radius, Radius);
		segment.IsLargeArc = (sweep > 180.0);
		segment.SweepDirection = SweepDirection.Clockwise;
		figure.Segments.Add(segment);

		PathGeometry geometry = new PathGeometry();
		geometry.Figures.Add(figure);
		geometry.Freeze();
		return geometry;
	}
}
