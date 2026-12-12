
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NeTracker.Analytics;
using NeTracker.Charts;

namespace NeTracker;

public partial class AnalyticsWindow
{
    private void RenderContent(AnalyticsSnapshot snapshot)
    {
        ContentPanel.Children.Clear();

        if (snapshot == null)
            return;

        var accent = (Brush)FindResource("AccentBrush");

        // ATTEMPT DURATION
        var line = new LineChart
        {
            Height = 220,
            Margin = new Thickness(0, 0, 0, 10)
        };

        var points = new List<LinePoint>();

        for (var i = 0; i < snapshot.Attempts.Count; i++)
        {
            var attempt = snapshot.Attempts[i];

            points.Add(new LinePoint(
                i + 1,
                attempt.DurationS,
                $"#{i + 1}",
                StageBrush(attempt.Stage),
                $"Этап {attempt.Stage.Label()}"));
        }

        line.SetData(
            points,
            "Длительность попыток, секунды");

        ContentPanel.Children.Add(line);

        // STAGES AND EXTRA LIVES
        var row = new UniformGrid
        {
            Columns = 2,
            Rows = 1,
            Margin = new Thickness(0, 0, 0, 10)
        };

        row.Children.Add(Bar(
            "Этапы",
            new[]
            {
                new BarItem(
                    "Р",
                    snapshot.Attempts.Count(a => a.Stage == Stage.P),
                    StageBrush(Stage.P)),

                new BarItem(
                    "T",
                    snapshot.Attempts.Count(a => a.Stage == Stage.T),
                    StageBrush(Stage.T)),

                new BarItem(
                    "S",
                    snapshot.Attempts.Count(a => a.Stage == Stage.S),
                    StageBrush(Stage.S)),

                new BarItem(
                    "ST",
                    snapshot.Attempts.Count(a => a.Stage == Stage.ST),
                    StageBrush(Stage.ST))
            }));

        row.Children.Add(Bar(
            "Доп. жизни",
            new[]
            {
                new BarItem(
                    "0",
                    snapshot.Attempts.Count(a => a.ExtraLives == 0),
                    accent),

                new BarItem(
                    "1",
                    snapshot.Attempts.Count(a => a.ExtraLives == 1),
                    accent),

                new BarItem(
                    "2",
                    snapshot.Attempts.Count(a => a.ExtraLives == 2),
                    accent)
            }));

        ContentPanel.Children.Add(row);

        // CAUSES AND SESSION TABLE
        RenderCauses(snapshot, accent);
        RenderSessionTable(snapshot, accent);
    }
}
