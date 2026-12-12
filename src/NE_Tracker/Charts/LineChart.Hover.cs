using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed partial class LineChart
{
    private const double MarkerRadius = 3.5;
    private const double HoverRadius = 10.0;
    private const double TooltipPadding = 8.0;

    private static readonly Brush TooltipBackgroundBrush = CreateFrozenBrush(
        Color.FromRgb(36, 32, 37));

    private static readonly Brush TooltipBorderBrush = CreateFrozenBrush(
        Color.FromArgb(0x66, 0xD9, 0x4B, 0x55));

    private static readonly Brush TooltipTitleBrush = CreateFrozenBrush(
        Color.FromRgb(234, 232, 230));

    private static readonly Brush TooltipTextBrush = CreateFrozenBrush(
        Color.FromRgb(146, 144, 152));

    private static readonly Pen TooltipBorderPen = CreateFrozenPen(
        TooltipBorderBrush,
        1.0);

    private static readonly Pen HoverRingPen = CreateFrozenPen(
        CreateFrozenBrush(Color.FromRgb(217, 75, 85)),
        1.5);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        var hovered = FindMarker(e.GetPosition(this));

        if (hovered == _hovered)
            return;

        _hovered = hovered;
        Cursor = hovered >= 0 ? Cursors.Hand : Cursors.Arrow;

        InvalidateVisual();
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);

        if (_hovered < 0)
            return;

        _hovered = -1;
        Cursor = Cursors.Arrow;

        InvalidateVisual();
    }

    private int FindMarker(Point position)
    {
        var best = -1;
        var bestDistance = HoverRadius * HoverRadius;

        for (var i = 0; i < _markers.Count; i++)
        {
            var delta = _markers[i].Position - position;
            var distance = delta.X * delta.X + delta.Y * delta.Y;

            if (distance > bestDistance)
                continue;

            bestDistance = distance;
            best = i;
        }

        return best;
    }

    private void DrawHover(
        DrawingContext dc,
        double width,
        double height,
        double dpi)
    {
        if (_hovered < 0 || _hovered >= _markers.Count)
            return;

        var marker = _markers[_hovered];
        var point = marker.Position;

        dc.DrawEllipse(null, HoverRingPen, point, HoverRadius, HoverRadius);
        dc.DrawEllipse(
            marker.Point.Brush,
            null,
            point,
            MarkerRadius + 0.5,
            MarkerRadius + 0.5);

        DrawTooltip(dc, width, height, dpi, point, marker.Point);
    }

    private static void DrawTooltip(
        DrawingContext dc,
        double width,
        double height,
        double dpi,
        Point anchor,
        LinePoint point)
    {
        var title = (point.Hint ?? string.Empty).Trim();
        var subtitle = string.IsNullOrWhiteSpace(point.Label)
            ? $"{point.Y:0.#} с"
            : $"{point.Label} · {point.Y:0.#} с";

        var titleText = CreateText(
            title,
            11,
            FontWeights.SemiBold,
            TooltipTitleBrush,
            dpi);

        var subtitleText = CreateText(
            subtitle,
            10,
            FontWeights.Normal,
            TooltipTextBrush,
            dpi);

        var textWidth = Math.Max(titleText.Width, subtitleText.Width);
        var textHeight = subtitleText.Height;

        if (title.Length > 0)
            textHeight += titleText.Height + 3;

        var boxWidth = textWidth + TooltipPadding * 2;
        var boxHeight = textHeight + TooltipPadding;

        var left = Clamp(
            anchor.X - boxWidth / 2,
            4,
            Math.Max(4, width - boxWidth - 4));

        var top = anchor.Y - boxHeight - 10;

        if (top < 4)
            top = anchor.Y + 10;

        top = Clamp(top, 4, Math.Max(4, height - boxHeight - 4));

        dc.DrawRoundedRectangle(
            TooltipBackgroundBrush,
            TooltipBorderPen,
            new Rect(left, top, boxWidth, boxHeight),
            6,
            6);

        var textLeft = left + TooltipPadding;
        var textTop = top + TooltipPadding / 2;

        if (title.Length > 0)
        {
            dc.DrawText(titleText, new Point(textLeft, textTop));
            textTop += titleText.Height + 3;
        }

        dc.DrawText(subtitleText, new Point(textLeft, textTop));
    }

    private static FormattedText CreateText(
        string text,
        double size,
        FontWeight weight,
        Brush brush,
        double dpi)
    {
        return new FormattedText(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface(
                new FontFamily("Segoe UI"),
                FontStyles.Normal,
                weight,
                FontStretches.Normal),
            size,
            brush,
            dpi);
    }

    private static double Clamp(double value, double min, double max)
    {
        if (value < min)
            return min;

        return value > max ? max : value;
    }
}
