using System.Linq;
using NeTracker.Analytics;

namespace NeTracker;

public partial class AnalyticsWindow
{
    private static SessionRow BuildRow(SessionSummary summary, AnalyticsSnapshot snapshot)
    {
        var attempts = snapshot.Attempts.Where(a => a.SessionId == summary.Session.Id).ToList();
        var late = attempts.Count(a => a.Stage.Rank() >= Stage.S.Rank());
        return new SessionRow
        {
            Session = $"{summary.Session.StartedAt.ToLocalTime():dd.MM.yyyy HH:mm} · #{summary.Session.Id}",
            Attempts = attempts.Count,
            LateShare = attempts.Count == 0 ? "0%" : $"{late * 100.0 / attempts.Count:0}%",
            AverageLives = attempts.Count == 0 ? "0.0" : attempts.Average(a => a.ExtraLives).ToString("0.0"),
            AverageDuration = attempts.Count == 0 ? "00:00:00" : TimeUtil.FormatDuration((int)attempts.Average(a => a.DurationS)),
        };
    }

    private sealed class SessionRow
    {
        public string Session { get; init; } = "";
        public int Attempts { get; init; }
        public string LateShare { get; init; } = "";
        public string AverageLives { get; init; } = "";
        public string AverageDuration { get; init; } = "";
    }
}
