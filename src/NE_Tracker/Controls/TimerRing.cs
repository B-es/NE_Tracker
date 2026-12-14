
using System;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Controls;

public sealed class TimerRing : FrameworkElement
{
    private const double StrokeThickness = 8.0;
    private const double RingInset = 8.0;

    private static readonly Brush BaseBrush = CreateFrozenBrush(
        Color.FromRgb(43, 43, 49));

    private static readonly Brush ActiveBrush = CreateFrozenBrush(
        Color.FromRgb(217, 75, 85));

    private static readonly Brush InactiveBrush = CreateFrozenBrush(
        Color.FromRgb(146, 144, 152));

    public static readonly DependencyProperty ProgressProperty =
        DependencyProperty.Register(
            nameof(Progress),
            typeof(double),
            typeof(TimerRing),
            new FrameworkPropertyMetadata(
                0.0,
                FrameworkPropertyMetadataOptions.AffectsRender,
                null,
                CoerceProgress));

    public static readonly DependencyProperty ActiveProperty =
        DependencyProperty.Register(
            nameof(Active),
            typeof(bool),
            typeof(TimerRing),
            new FrameworkPropertyMetadata(
                false,
                FrameworkPropertyMetadataOptions.AffectsRender));

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public bool Active
    {
        get => (bool)GetValue(ActiveProperty);
        set => SetValue(ActiveProperty, value);
    }

    private static object CoerceProgress(
        DependencyObject d,
        object value)
    {
        var progress = (double)value;

        if (double.IsNaN(progress) || double.IsInfinity(progress))
            return 0.0;

        return Math.Max(0.0, Math.Min(1.0, progress));
    }

    private static Brush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var size = Math.Min(ActualWidth, ActualHeight);

        if (size <= 0)
            return;

        var center = new Point(
            ActualWidth / 2.0,
            ActualHeight / 2.0);

        var radius = Math.Max(1.0, size / 2.0 - RingInset);

        var basePen = CreatePen(BaseBrush);

        dc.DrawEllipse(
            null,
            basePen,
            center,
            radius,
            radius);

        if (Progress <= 0)
            return;

        var accentBrush = Active ? ActiveBrush : InactiveBrush;
        var accentPen = CreatePen(accentBrush);

        // Полный круг рисуем двумя дугами,
        // поскольку начальная и конечная точки совпадают.
        if (Progress >= 1.0)
        {
            var top = new Point(center.X, center.Y - radius);
            var bottom = new Point(center.X, center.Y + radius);

            var fullCircle = new StreamGeometry();

            using (var ctx = fullCircle.Open())
            {
                ctx.BeginFigure(top, false, false);

                ctx.ArcTo(
                    bottom,
                    new Size(radius, radius),
                    0,
                    false,
                    SweepDirection.Clockwise,
                    true,
                    false);

                ctx.ArcTo(
                    top,
                    new Size(radius, radius),
                    0,
                    false,
                    SweepDirection.Clockwise,
                    true,
                    false);
            }

            fullCircle.Freeze();
            dc.DrawGeometry(null, accentPen, fullCircle);

            return;
        }

        const double startAngle = -90.0;

        var sweep = 360.0 * Progress;
        var endAngle = startAngle + sweep;

        var startPoint = new Point(
            center.X + radius * Math.Cos(startAngle * Math.PI / 180.0),
            center.Y + radius * Math.Sin(startAngle * Math.PI / 180.0));

        var endPoint = new Point(
            center.X + radius * Math.Cos(endAngle * Math.PI / 180.0),
            center.Y + radius * Math.Sin(endAngle * Math.PI / 180.0));

        var geometry = new StreamGeometry();

        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(startPoint, false, false);

            // More than half a turn must be the large arc, otherwise WPF picks
            // the short way round and the segment cuts inside the circle.
            ctx.ArcTo(
                endPoint,
                new Size(radius, radius),
                0,
                sweep > 180.0,
                SweepDirection.Clockwise,
                true,
                false);
        }

        geometry.Freeze();

        dc.DrawGeometry(null, accentPen, geometry);
    }

    private static Pen CreatePen(Brush brush)
    {
        var pen = new Pen(brush, StrokeThickness)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };

        pen.Freeze();
        return pen;
    }
}
