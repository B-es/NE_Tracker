using System.Collections.Generic;

namespace NeTracker.Data;

public partial class Repository
{
    public List<SessionSummary> ListSessions()
    {
        var result = new List<SessionSummary>();
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT s.*, COUNT(a.id) AS attempt_count,
                   COALESCE(MAX(CASE a.stage
                       WHEN 'P' THEN 1 WHEN 'T' THEN 2 WHEN 'S' THEN 3 WHEN 'ST' THEN 4
                       ELSE 0 END), 0) AS best_rank
            FROM sessions s
            LEFT JOIN attempts a ON a.session_id = s.id
            GROUP BY s.id
            ORDER BY s.started_at DESC, s.id DESC;
            """;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new SessionSummary(
                ReadSession(reader),
                reader.GetInt32(reader.GetOrdinal("attempt_count")),
                StageInfo.FromRank(reader.GetInt32(reader.GetOrdinal("best_rank")))));
        }
        return result;
    }
}
