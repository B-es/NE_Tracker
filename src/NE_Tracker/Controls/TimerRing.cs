using System;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Controls;

public sealed class TimerRing : FrameworkElement
{
    public double Progress { get; set; }
    public bool Active { get; set; }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        var size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 0) return;
        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        var radius = Math.Max(1, size / 2 - 8);
        var basePen = new Pen(new SolidColorBrush(Color.FromRgb(43, 47, 54)), 8) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        dc.DrawEllipse(null, basePen, center, radius, radius);
        if (Progress <= 0) return;
        var start = -90.0;
        var end = start + 360.0 * Math.Min(1, Math.Max(0, Progress));
        var startPoint = new Point(center.X + radius * Math.Cos(start * Math.PI / 180), center.Y + radius * Math.Sin(start * Math.PI / 180));
        var endPoint = new Point(center.X + radius * Math.Cos(end * Math.PI / 180), center.Y + radius * Math.Sin(end * Math.PI / 180));
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(startPoint, false, false);
            ctx.ArcTo(endPoint, new Size(radius, radius), 0, end - start > 180, SweepDirection.Clockwise, true, false);
        }
        var accent = Active ? Color.FromRgb(216, 67, 75) : Color.FromRgb(122, 128, 138);
        dc.DrawGeometry(null, new Pen(new SolidColorBrush(accent), 8) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, geometry);
    }
}
