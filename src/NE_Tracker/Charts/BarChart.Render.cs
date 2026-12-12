
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class BarChart
{
    private static readonly Brush ChartBackgroundBrush = CreateFrozenBrush(
        Color.FromRgb(26, 27, 31));

    private static readonly Brush ChartBorderBrush = CreateFrozenBrush(
        Color.FromRgb(52, 52, 59));

    private static readonly Brush ChartTitleBrush = CreateFrozenBrush(
        Color.FromRgb(146, 144, 152));

    private static readonly Pen ChartBorderPen = CreateFrozenPen(
        ChartBorderBrush,
        1.0);

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var width = Math.Max(1, ActualWidth);
        var height = Math.Max(1, ActualHeight);

        var bounds = new Rect(0, 0, width, height);

        dc.DrawRoundedRectangle(
            ChartBackgroundBrush,
            ChartBorderPen,
            bounds,
            9,
            9);

        var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;

        if (!string.IsNullOrWhiteSpace(Caption))
        {
            var title = new FormattedText(
                Caption,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(
                    new FontFamily("Segoe UI"),
                    FontStyles.Normal,
                    FontWeights.SemiBold,
                    FontStretches.Normal),
                11,
                ChartTitleBrush,
                dpi);

            dc.DrawText(title, new Point(14, 10));
        }

        if (_items != null && _items.Count > 0)
        {
            DrawBars(dc, width, height, dpi);
        }
    }

    private static Brush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static Pen CreateFrozenPen(Brush brush, double thickness)
    {
        var pen = new Pen(brush, thickness);
        pen.Freeze();
        return pen;
    }
}
