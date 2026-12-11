using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NeTracker.Analytics;
using NeTracker.Charts;

namespace NeTracker;

public partial class AnalyticsWindow
{
    private void RenderCauses(AnalyticsSnapshot snapshot, Brush accent)
    {
        var chart = new BarChart { Height = 220, Margin = new Thickness(0, 0, 0, 10) };
        chart.SetData(new[]
        {
            new BarItem("М", CountCause(snapshot, 'M'), accent),
            new BarItem("О", CountCause(snapshot, 'O'), accent),
            new BarItem("Н", CountCause(snapshot, 'N'), accent),
        }, "Причины потери жизней");
        ContentPanel.Children.Add(chart);
    }

    private static BarChart Bar(string caption, IEnumerable<BarItem> items)
    {
        var chart = new BarChart { Height = 240, Margin = new Thickness(0, 0, 5, 0) };
        chart.SetData(items.ToList(), caption);
        return chart;
    }

    private static int CountCause(AnalyticsSnapshot snapshot, char cause) =>
        snapshot.Attempts.Sum(a => a.CauseSequence.Count(c => c == cause));

    private static Brush StageBrush(Stage stage) => stage switch
    {
        Stage.P => new SolidColorBrush(Color.FromRgb(160, 166, 175)),
        Stage.T => new SolidColorBrush(Color.FromRgb(224, 164, 88)),
        Stage.S => new SolidColorBrush(Color.FromRgb(111, 191, 139)),
        _ => new SolidColorBrush(Color.FromRgb(216, 67, 75)),
    };
}
