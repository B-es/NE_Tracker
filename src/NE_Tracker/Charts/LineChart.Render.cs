using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class LineChart
{
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        var width = Math.Max(1, ActualWidth);
        var height = Math.Max(1, ActualHeight);
        dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(29, 32, 37)),
            new Pen(new SolidColorBrush(Color.FromRgb(52, 57, 65)), 1),
            new Rect(0, 0, width, height), 9, 9);
        var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        var title = new FormattedText(Caption, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface("Segoe UI"), 11, Brushes.Gray, dpi);
        dc.DrawText(title, new Point(14, 10));
        if (_points.Count == 0) return;
        DrawPlot(dc, width, height, dpi);
    }
}
