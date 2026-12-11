using System;

namespace NeTracker.Data;

public partial class Repository
{
    public Session CreateSession(DateTimeOffset startedAt, string preState = "")
    {
        using var connection = _database.Open();
        using var transaction = _database.BeginImmediate(connection);
        using (var active = connection.CreateCommand())
        {
            active.Transaction = transaction;
            active.CommandText = "SELECT id FROM sessions WHERE status='active' LIMIT 1;";
            if (active.ExecuteScalar() is not null)
                throw new ConflictException("Уже есть активная сессия");
        }
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT INTO sessions(started_at,ended_at,pre_state,post_note,status) VALUES ($started,NULL,$pre,'','active'); SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$started", TimeUtil.ToIso(startedAt));
        command.Parameters.AddWithValue("$pre", preState.Trim());
        var id = Convert.ToInt64(command.ExecuteScalar());
        transaction.Commit();
        return GetSession(id);
    }
}
