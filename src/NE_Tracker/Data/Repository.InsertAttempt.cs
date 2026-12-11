using System;

namespace NeTracker.Data;

public partial class Repository
{
    private Attempt InsertAttempt(long sessionId, DateTimeOffset startedAt, int durationS,
        Stage stage, int extraLives, string causes, DateTimeOffset savedAt)
    {
        using var connection = _database.Open();
        using var transaction = _database.BeginImmediate(connection);
        using (var status = connection.CreateCommand())
        {
            status.Transaction = transaction;
            status.CommandText = "SELECT status FROM sessions WHERE id=$id;";
            status.Parameters.AddWithValue("$id", sessionId);
            var value = status.ExecuteScalar() as string;
            if (value is null) throw new NotFoundException("Сессия не найдена");
            if (value != "active") throw new ConflictException("Нельзя сохранить попытку в завершённую сессию");
        }
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT INTO attempts(session_id,ordinal,started_at,duration_s,stage,extra_lives,cause_sequence,saved_at) VALUES ($session,(SELECT COALESCE(MAX(ordinal),0)+1 FROM attempts WHERE session_id=$session),$started,$duration,$stage,$lives,$causes,$saved); SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$session", sessionId);
        command.Parameters.AddWithValue("$started", TimeUtil.ToIso(startedAt));
        command.Parameters.AddWithValue("$duration", durationS);
        command.Parameters.AddWithValue("$stage", stage.ToString());
        command.Parameters.AddWithValue("$lives", extraLives);
        command.Parameters.AddWithValue("$causes", causes);
        command.Parameters.AddWithValue("$saved", TimeUtil.ToIso(savedAt));
        var id = Convert.ToInt64(command.ExecuteScalar());
        transaction.Commit();
        return GetAttempt(id);
    }
}
