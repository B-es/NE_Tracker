
using System;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class LineChart
{
    private void DrawLine(
        DrawingContext dc,
        (
            double Left,
            double Top,
            double Width,
            double Height,
            double MinX,
            double MaxX,
            double MaxY
        ) b)
    {
        if (_points == null || _points.Count == 0)
            return;

        if (b.Width <= 0 || b.Height <= 0)
            return;

        var xRange = b.MaxX - b.MinX;

        if (xRange <= 0 || double.IsNaN(xRange) ||
            double.IsInfinity(xRange))
            return;

        var maxY = b.MaxY;

        if (maxY <= 0 || double.IsNaN(maxY) ||
            double.IsInfinity(maxY))
            maxY = 1.0;

        var geometry = new StreamGeometry();

        using (var ctx = geometry.Open())
        {
            var first = true;

            foreach (var p in _points)
            {
                if (p == null ||
                    double.IsNaN(p.X) ||
                    double.IsNaN(p.Y) ||
                    double.IsInfinity(p.X) ||
                    double.IsInfinity(p.Y))
                    continue;

                var point = new Point(
                    b.Left + (p.X - b.MinX) / xRange * b.Width,
                    b.Top + b.Height - p.Y / maxY * b.Height);

                if (first)
                {
                    ctx.BeginFigure(point, false, false);
                    first = false;
                }
                else
                {
                    ctx.LineTo(point, true, false);
                }
            }
        }

        geometry.Freeze();

        var lineBrush = new SolidColorBrush(
            Color.FromRgb(217, 75, 85));

        lineBrush.Freeze();

        var linePen = new Pen(lineBrush, 2.0)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };

        linePen.Freeze();

        dc.DrawGeometry(null, linePen, geometry);

        foreach (var p in _points)
        {
            if (p == null ||
                double.IsNaN(p.X) ||
                double.IsNaN(p.Y) ||
                double.IsInfinity(p.X) ||
                double.IsInfinity(p.Y))
                continue;

            var point = new Point(
                b.Left + (p.X - b.MinX) / xRange * b.Width,
                b.Top + b.Height - p.Y / maxY * b.Height);

            var markerBrush = p.Brush ?? lineBrush;

            dc.DrawEllipse(
                markerBrush,
                null,
                point,
                3.5,
                3.5);

            _markers.Add(new Marker(point, p));
        }
    }
}
