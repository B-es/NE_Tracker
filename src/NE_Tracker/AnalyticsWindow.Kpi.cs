
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NeTracker.Analytics;

namespace NeTracker;

public partial class AnalyticsWindow
{
    private void RenderKpi(AnalyticsSnapshot snapshot)
    {
        KpiPanel.Children.Clear();

        if (snapshot == null)
            return;

        var closed = snapshot.Sessions
            .Where(s => s.Session.EndedAt.HasValue)
            .ToList();

        var total = closed.Sum(s =>
            Math.Max(
                0,
                (s.Session.EndedAt!.Value - s.Session.StartedAt)
                    .TotalSeconds));

        var average = closed.Count == 0
            ? 0
            : total / closed.Count;

        var best = snapshot.Attempts.Count == 0
            ? null
            : (Stage?)snapshot.Attempts.Max(a => a.Stage);

        AddCard("СЕССИИ", snapshot.Sessions.Count.ToString(), 0);
        AddCard("ПОПЫТКИ", snapshot.Attempts.Count.ToString(), 1);
        AddCard("ВРЕМЯ", TimeUtil.FormatDuration((int)total), 2);
        AddCard("СРЕДНЯЯ СЕССИЯ", TimeUtil.FormatDuration((int)average), 3);
        AddCard("ЛУЧШИЙ ЭТАП", best?.Label() ?? "—", 4);
    }

    private void AddCard(string title, string value, int index)
    {
        var stack = new StackPanel
        {
            Orientation = Orientation.Vertical
        };

        stack.Children.Add(new TextBlock
        {
            Text = title,
            Style = (Style)FindResource("Eyebrow"),
            Margin = new Thickness(0, 0, 0, 7)
        });

        stack.Children.Add(new TextBlock
        {
            Text = value,
            FontSize = 22,
            FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)FindResource("TextBrush"),
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        });

        var border = new Border
        {
            Style = (Style)FindResource("Card"),
            Margin = new Thickness(0, 0, index == 4 ? 0 : 6, 0),
            MinWidth = 0,
            Child = stack
        };

        KpiPanel.Children.Add(border);
    }
}
