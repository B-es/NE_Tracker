
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed record BarItem(
    string Label,
    double Value,
    Brush Brush);

public sealed partial class BarChart : FrameworkElement
{
    private IReadOnlyList<BarItem> _items = Array.Empty<BarItem>();

    private const double LeftPadding = 12.0;
    private const double RightPadding = 52.0;
    private const double LabelWidth = 64.0;
    private const double TopPadding = 30.0;
    private const double BottomPadding = 12.0;
    private const double BarHeight = 12.0;
    private const double BarGap = 13.0;

    private static readonly Brush TextBrush = CreateFrozenBrush(
        Color.FromRgb(234, 232, 230));

    private static readonly Brush MutedBrush = CreateFrozenBrush(
        Color.FromRgb(146, 144, 152));

    private static readonly Brush TrackBrush = CreateFrozenBrush(
        Color.FromRgb(43, 43, 49));

    private static readonly Brush AccentBrush = CreateFrozenBrush(
        Color.FromRgb(217, 75, 85));

    public string Caption { get; set; } = "";

    public IReadOnlyList<BarItem> Items => _items;

    public void SetData(
        IReadOnlyList<BarItem> items,
        string caption = "")
    {
        _items = items ?? Array.Empty<BarItem>();
        Caption = caption ?? "";

        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var width = ActualWidth;
        var height = ActualHeight;

        if (width <= 0 || height <= 0)
            return;

        DrawCaption(dc, width);

        if (_items.Count == 0)
        {
            DrawEmptyState(dc, width, height);
            return;
        }

        var validItems = _items
            .Where(item => item != null)
            .ToList();

        if (validItems.Count == 0)
        {
            DrawEmptyState(dc, width, height);
            return;
        }

        var maxValue = validItems
            .Where(item => !double.IsNaN(item.Value)
                        && !double.IsInfinity(item.Value))
            .Select(item => Math.Max(0, item.Value))
            .DefaultIfEmpty(0)
            .Max();

        var availableWidth = Math.Max(
            0,
            width - LeftPadding - RightPadding - LabelWidth);

        var rowHeight = Math.Max(
            BarHeight + BarGap,
            (height - TopPadding - BottomPadding) / validItems.Count);

        var y = TopPadding;

        foreach (var item in validItems)
        {
            if (y + rowHeight > height)
                break;

            DrawBar(
                dc,
                item,
                y,
                availableWidth,
                maxValue);

            y += rowHeight;
        }
    }

    private void DrawCaption(DrawingContext dc, double width)
    {
        if (string.IsNullOrWhiteSpace(Caption))
            return;

        var text = CreateText(
            Loc.Tr(Caption),
            12,
            TextBrush,
            FontWeights.SemiBold);

        dc.DrawText(text, new Point(LeftPadding, 5));
    }

    private void DrawBar(
        DrawingContext dc,
        BarItem item,
        double y,
        double availableWidth,
        double maxValue)
    {
        var label = CreateText(
            item.Label ?? "",
            11,
            MutedBrush);

        dc.DrawText(
            label,
            new Point(LeftPadding, y + (BarHeight - label.Height) / 2));

        var barX = LeftPadding + LabelWidth;

        var trackRect = new Rect(
            barX,
            y,
            availableWidth,
            BarHeight);

        dc.DrawRoundedRectangle(
            TrackBrush,
            null,
            trackRect,
            6,
            6);

        var value = double.IsNaN(item.Value)
                 || double.IsInfinity(item.Value)
            ? 0
            : Math.Max(0, item.Value);

        var progress = maxValue > 0
            ? value / maxValue
            : 0;

        var barWidth = availableWidth * progress;

        if (barWidth > 0)
        {
            var brush = item.Brush ?? AccentBrush;

            var barRect = new Rect(
                barX,
                y,
                barWidth,
                BarHeight);

            dc.DrawRoundedRectangle(
                brush,
                null,
                barRect,
                6,
                6);
        }

        var valueText = CreateText(
            value.ToString("0.##", CultureInfo.CurrentCulture),
            11,
            TextBrush,
            FontWeights.SemiBold);

        dc.DrawText(
            valueText,
            new Point(
                barX + availableWidth + 9,
                y + (BarHeight - valueText.Height) / 2));
    }

    private void DrawEmptyState(
        DrawingContext dc,
        double width,
        double height)
    {
        var text = CreateText(
            "Нет данных для отображения",
            12,
            MutedBrush);

        dc.DrawText(
            text,
            new Point(
                Math.Max(LeftPadding, (width - text.Width) / 2),
                Math.Max(TopPadding, (height - text.Height) / 2)));
    }

    private FormattedText CreateText(
        string value,
        double fontSize,
        Brush brush,
        FontWeight? weight = null)
    {
        return new FormattedText(
            value,
            CultureInfo.CurrentUICulture,
            FlowDirection.LeftToRight,
            new Typeface(
                new FontFamily("Segoe UI"),
                FontStyles.Normal,
                weight ?? FontWeights.Normal,
                FontStretches.Normal),
            fontSize,
            brush,
            VisualTreeHelper.GetDpi(this).PixelsPerDip);
    }

    private static Brush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
