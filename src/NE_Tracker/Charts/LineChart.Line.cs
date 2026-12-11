using System;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class LineChart
{
    private void DrawLine(DrawingContext dc, (double Left, double Top, double Width, double Height, double MinX, double MaxX, double MaxY) b)
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            var first = true;
            foreach (var p in _points)
            {
                var point = new Point(
                    b.Left + (p.X - b.MinX) / (b.MaxX - b.MinX) * b.Width,
                    b.Top + b.Height - p.Y / b.MaxY * b.Height);
                if (first) { ctx.BeginFigure(point, false, false); first = false; }
                else ctx.LineTo(point, true, false);
            }
        }
        dc.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromRgb(216, 67, 75)), 2), geometry);
        foreach (var p in _points)
        {
            var point = new Point(
                b.Left + (p.X - b.MinX) / (b.MaxX - b.MinX) * b.Width,
                b.Top + b.Height - p.Y / b.MaxY * b.Height);
            dc.DrawEllipse(p.Brush, null, point, 3.5, 3.5);
        }
    }
}
