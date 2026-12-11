using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class BarChart
{
    private void DrawBars(DrawingContext dc, double width, double height, double dpi)
    {
        var max = 1.0;
        foreach (var item in _items) max = Math.Max(max, item.Value);
        var left = 18.0; var top = 42.0; var bottom = 30.0; var gap = 12.0;
        var barWidth = Math.Max(12.0, (width - left - 18 - gap * (_items.Count - 1)) / _items.Count);
        for (var i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            var barHeight = (height - top - bottom) * (item.Value / max);
            var x = left + i * (barWidth + gap);
            var y = height - bottom - barHeight;
            dc.DrawRoundedRectangle(item.Brush, null, new Rect(x, y, barWidth, Math.Max(1, barHeight)), 4, 4);
            var label = new FormattedText(item.Label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface("Segoe UI"), 10, Brushes.LightGray, dpi);
            dc.DrawText(label, new Point(x, height - 22));
            var value = new FormattedText(item.Value.ToString("0.#", CultureInfo.InvariantCulture),
                CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 10, Brushes.White, dpi);
            dc.DrawText(value, new Point(x + (barWidth - value.Width) / 2, Math.Max(34, y - 17)));
        }
    }
}
