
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
        var chart = new BarChart
        {
            Height = 220,
            Margin = new Thickness(0, 0, 0, 10)
        };

        chart.SetData(
            new[]
            {
                new BarItem(Cause.M.Label(), CountCause(snapshot, 'M'), accent),
                new BarItem(Cause.O.Label(), CountCause(snapshot, 'O'), accent),
                new BarItem(Cause.N.Label(), CountCause(snapshot, 'N'), accent)
            },
            Loc.Tr("Причины потери жизней"));

        ContentPanel.Children.Add(chart);
    }

    private static BarChart Bar(
        string caption,
        IEnumerable<BarItem> items)
    {
        var chart = new BarChart
        {
            Height = 240,
            Margin = new Thickness(0, 0, 5, 0)
        };

        chart.SetData(items.ToList(), caption);
        return chart;
    }

    private static int CountCause(
        AnalyticsSnapshot snapshot,
        char cause) =>
        snapshot.Attempts.Sum(
            a => a.CauseSequence.Count(c => c == cause));

    private Brush StageBrush(Stage stage)
    {
        var resourceKey = stage switch
        {
            Stage.P => "MutedBrush",
            Stage.T => "WarningBrush",
            Stage.S => "SuccessBrush",
            _ => "AccentBrush"
        };

        return (Brush)FindResource(resourceKey);
    }
}
