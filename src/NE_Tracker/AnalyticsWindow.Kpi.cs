using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NeTracker.Analytics;

namespace NeTracker;

public partial class AnalyticsWindow
{
    private void RenderKpi(AnalyticsSnapshot snapshot)
    {
        KpiPanel.Children.Clear();
        var closed = snapshot.Sessions.Where(s => s.Session.EndedAt.HasValue).ToList();
        var total = closed.Sum(s => (int)Math.Max(0, (s.Session.EndedAt!.Value - s.Session.StartedAt).TotalSeconds));
        var average = closed.Count == 0 ? 0 : total / closed.Count;
        var best = snapshot.Attempts.Count == 0 ? null : (Stage?)snapshot.Attempts.Max(a => a.Stage);
        AddCard("СЕССИИ", snapshot.Sessions.Count.ToString(), 0);
        AddCard("ПОПЫТКИ", snapshot.Attempts.Count.ToString(), 1);
        AddCard("ВРЕМЯ", TimeUtil.FormatDuration(total), 2);
        AddCard("СРЕДНЯЯ СЕССИЯ", TimeUtil.FormatDuration(average), 3);
        AddCard("ЛУЧШИЙ ЭТАП", best?.Label() ?? "—", 4);
    }

    private void AddCard(string title, string value, int index)
    {
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = title, Style = (Style)FindResource("Eyebrow") });
        stack.Children.Add(new TextBlock { Text = value, FontSize = 22, FontWeight = FontWeights.SemiBold });
        var border = new Border
        {
            Style = (Style)FindResource("Card"),
            Margin = new Thickness(index == 4 ? 0 : 0, 0, index == 4 ? 0 : 6, 0),
            Child = stack,
        };
        KpiPanel.Children.Add(border);
    }
}
