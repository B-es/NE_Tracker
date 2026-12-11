using System;

namespace NeTracker.Data;

public partial class Repository
{
    public Session FinishSession(long id, DateTimeOffset endedAt, string postNote = "", bool recovered = false)
    {
        var session = GetSession(id);
        if (session.Status != SessionStatus.Active)
            throw new ConflictException("Сессия уже завершена");
        if (endedAt < session.StartedAt)
            throw new ValidationException("Время завершения раньше времени начала");
        using var connection = _database.Open();
        using var transaction = _database.BeginImmediate(connection);
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "UPDATE sessions SET ended_at=$ended, post_note=$note, status=$status WHERE id=$id AND status='active';";
        command.Parameters.AddWithValue("$ended", TimeUtil.ToIso(endedAt));
        command.Parameters.AddWithValue("$note", postNote.Trim());
        command.Parameters.AddWithValue("$status", recovered ? "recovered" : "completed");
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() != 1)
            throw new ConflictException("Не удалось завершить сессию");
        transaction.Commit();
        return GetSession(id);
    }
}
