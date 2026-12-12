
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class LineChart
{
    private (double Left, double Top, double Width, double Height,
        double MinX, double MaxX, double MaxY) PlotBounds(
            double width,
            double height)
    {
        const double left = 42.0;
        const double top = 40.0;
        const double right = 16.0;
        const double bottom = 28.0;

        var minX = 0.0;
        var maxX = 1.0;
        var maxY = 1.0;

        var hasValidPoint = false;

        if (_points != null)
        {
            foreach (var point in _points)
            {
                if (point == null ||
                    double.IsNaN(point.X) ||
                    double.IsNaN(point.Y) ||
                    double.IsInfinity(point.X) ||
                    double.IsInfinity(point.Y))
                {
                    continue;
                }

                if (!hasValidPoint)
                {
                    minX = point.X;
                    maxX = point.X;
                    maxY = Math.Max(0.0, point.Y);
                    hasValidPoint = true;
                    continue;
                }

                minX = Math.Min(minX, point.X);
                maxX = Math.Max(maxX, point.X);
                maxY = Math.Max(maxY, point.Y);
            }
        }

        if (maxX <= minX)
            maxX = minX + 1.0;

        if (maxY <= 0 ||
            double.IsNaN(maxY) ||
            double.IsInfinity(maxY))
        {
            maxY = 1.0;
        }

        return (
            left,
            top,
            Math.Max(0.0, width - left - right),
            Math.Max(0.0, height - top - bottom),
            minX,
            maxX,
            maxY
        );
    }

    private void DrawPlot(
        DrawingContext dc,
        double width,
        double height,
        double dpi)
    {
        if (width <= 0 || height <= 0)
            return;

        var b = PlotBounds(width, height);

        if (b.Width <= 0 || b.Height <= 0)
            return;

        var gridBrush = new SolidColorBrush(
            Color.FromRgb(52, 52, 59));

        gridBrush.Freeze();

        var gridPen = new Pen(gridBrush, 1.0);
        gridPen.Freeze();

        var labelBrush = new SolidColorBrush(
            Color.FromRgb(146, 144, 152));

        labelBrush.Freeze();

        for (var i = 0; i <= 4; i++)
        {
            var y = b.Top + b.Height * i / 4.0;

            dc.DrawLine(
                gridPen,
                new Point(b.Left, y),
                new Point(b.Left + b.Width, y));

            var value = b.MaxY * (4 - i) / 4.0;

            var label = new FormattedText(
                value.ToString(
                    "0.##",
                    CultureInfo.InvariantCulture),
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(
                    new FontFamily("Segoe UI"),
                    FontStyles.Normal,
                    FontWeights.Normal,
                    FontStretches.Normal),
                9,
                labelBrush,
                dpi);

            dc.DrawText(
                label,
                new Point(8, y - label.Height / 2.0));
        }

        DrawLine(dc, b);
    }
}
