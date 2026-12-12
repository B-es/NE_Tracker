
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace NeTracker.Charts;

public sealed record LinePoint(
    double X,
    double Y,
    string Label,
    Brush Brush,
    string Hint = "");

public sealed partial class LineChart : FrameworkElement
{
    private IReadOnlyList<LinePoint> _points =
        Array.Empty<LinePoint>();

    private readonly List<Marker> _markers = new();

    private int _hovered = -1;

    public string Caption { get; set; } = "";

    public void SetData(
        IReadOnlyList<LinePoint> points,
        string caption = "")
    {
        _points = points ?? Array.Empty<LinePoint>();
        Caption = caption ?? "";
        _hovered = -1;

        InvalidateVisual();
    }

    private readonly record struct Marker(Point Position, LinePoint Point);
}
