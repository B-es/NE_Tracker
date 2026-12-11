using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class LineChart
{
    private (double Left, double Top, double Width, double Height, double MinX, double MaxX, double MaxY) PlotBounds(double width, double height)
    {
        var left = 42.0; var top = 40.0; var right = 16.0; var bottom = 28.0;
        var minX = _points[0].X; var maxX = _points[0].X; var maxY = 1.0;
        foreach (var p in _points) { minX = Math.Min(minX, p.X); maxX = Math.Max(maxX, p.X); maxY = Math.Max(maxY, p.Y); }
        if (maxX == minX) maxX = minX + 1;
        return (left, top, width - left - right, height - top - bottom, minX, maxX, maxY);
    }

    private void DrawPlot(DrawingContext dc, double width, double height, double dpi)
    {
        var b = PlotBounds(width, height);
        var gridPen = new Pen(new SolidColorBrush(Color.FromRgb(45, 50, 57)), 1);
        for (var i = 0; i <= 4; i++)
        {
            var y = b.Top + b.Height * i / 4;
            dc.DrawLine(gridPen, new Point(b.Left, y), new Point(b.Left + b.Width, y));
            var label = new FormattedText((b.MaxY * (4 - i) / 4).ToString("0", CultureInfo.InvariantCulture),
                CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 9, Brushes.Gray, dpi);
            dc.DrawText(label, new Point(8, y - 6));
        }
        DrawLine(dc, b);
    }
}
