using System;
using System.Collections.Generic;
using System.Windows;

namespace NeTracker.Charts;

public sealed record BarItem(string Label, double Value, System.Windows.Media.Brush Brush);

public sealed partial class BarChart : FrameworkElement
{
    private IReadOnlyList<BarItem> _items = Array.Empty<BarItem>();
    public string Caption { get; set; } = "";

    public void SetData(IReadOnlyList<BarItem> items, string caption = "")
    {
        _items = items;
        Caption = caption;
        InvalidateVisual();
    }
}
