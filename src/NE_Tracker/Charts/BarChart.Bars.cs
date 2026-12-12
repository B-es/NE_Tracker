
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class BarChart
{
    private void DrawBars(
        DrawingContext dc,
        double width,
        double height,
        double dpi)
    {
        if (_items == null || _items.Count == 0)
            return;

        if (width <= 0 || height <= 0)
            return;

        var left = 18.0;
        var right = 18.0;
        var top = 42.0;
        var bottom = 30.0;
        var gap = 12.0;

        var chartWidth = Math.Max(0, width - left - right);
        var chartHeight = Math.Max(0, height - top - bottom);

        if (chartWidth <= 0 || chartHeight <= 0)
            return;

        var count = _items.Count;
        var totalGaps = gap * Math.Max(0, count - 1);
        var barWidth = Math.Max(
            1.0,
            (chartWidth - totalGaps) / count);

        var max = 1.0;

        foreach (var item in _items)
        {
            if (item == null ||
                double.IsNaN(item.Value) ||
                double.IsInfinity(item.Value))
                continue;

            max = Math.Max(max, Math.Max(0, item.Value));
        }

        for (var i = 0; i < count; i++)
        {
            var item = _items[i];

            if (item == null)
                continue;

            var value = double.IsNaN(item.Value) ||
                        double.IsInfinity(item.Value)
                ? 0
                : Math.Max(0, item.Value);

            var progress = value / max;
            var barHeight = chartHeight * progress;

            var x = left + i * (barWidth + gap);
            var y = height - bottom - barHeight;

            var brush = item.Brush ?? Brushes.Gray;

            var barRect = new Rect(
                x,
                y,
                barWidth,
                Math.Max(1, barHeight));

            dc.DrawRoundedRectangle(
                brush,
                null,
                barRect,
                5,
                5);

            var label = new FormattedText(
                item.Label ?? "",
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(
                    new FontFamily("Segoe UI"),
                    FontStyles.Normal,
                    FontWeights.Normal,
                    FontStretches.Normal),
                10,
                new SolidColorBrush(Color.FromRgb(146, 144, 152)),
                dpi);

            var labelX = x + (barWidth - label.Width) / 2;

            dc.DrawText(
                label,
                new Point(
                    Math.Max(left, labelX),
                    height - bottom + 8));

            var valueText = new FormattedText(
                value.ToString(
                    "0.#",
                    CultureInfo.InvariantCulture),
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(
                    new FontFamily("Segoe UI"),
                    FontStyles.Normal,
                    FontWeights.SemiBold,
                    FontStretches.Normal),
                10,
                new SolidColorBrush(Color.FromRgb(234, 232, 230)),
                dpi);

            var valueX = x + (barWidth - valueText.Width) / 2;

            dc.DrawText(
                valueText,
                new Point(
                    Math.Max(left, valueX),
                    Math.Max(top - 17, y - 18)));
        }
    }
}
