using System;
using System.Collections.Generic;
using NeTracker.Data;

namespace NeTracker.Analytics;

public sealed record AnalyticsSnapshot(
    IReadOnlyList<SessionSummary> Sessions,
    IReadOnlyList<Attempt> Attempts);

public static class AnalyticsData
{
    public static AnalyticsSnapshot Load(Repository repository, DateTime? start = null, DateTime? end = null)
    {
        var sessions = new List<SessionSummary>();
        var attempts = new List<Attempt>();
        foreach (var summary in repository.ListSessions())
        {
            var localDate = summary.Session.StartedAt.LocalDateTime.Date;
            if (start.HasValue && localDate < start.Value.Date) continue;
            if (end.HasValue && localDate > end.Value.Date) continue;
            sessions.Add(summary);
            attempts.AddRange(repository.AttemptsForSession(summary.Session.Id));
        }
        return new AnalyticsSnapshot(sessions, attempts);
    }
}
