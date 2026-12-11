using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace NeTracker.Data;

public partial class Repository
{
    public List<Attempt> AttemptsForSession(long sessionId)
    {
        var result = new List<Attempt>();
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM attempts WHERE session_id=$id ORDER BY ordinal;";
        command.Parameters.AddWithValue("$id", sessionId);
        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(ReadAttempt(reader));
        return result;
    }

    public int AttemptCount(long sessionId)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM attempts WHERE session_id=$id;";
        command.Parameters.AddWithValue("$id", sessionId);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static Attempt ReadAttempt(SqliteDataReader reader) => new(
        reader.GetInt64(reader.GetOrdinal("id")),
        reader.GetInt64(reader.GetOrdinal("session_id")),
        reader.GetInt32(reader.GetOrdinal("ordinal")),
        TimeUtil.FromIso(reader.GetString(reader.GetOrdinal("started_at"))),
        reader.GetInt32(reader.GetOrdinal("duration_s")),
        StageInfo.FromDb(reader.GetString(reader.GetOrdinal("stage"))),
        reader.GetInt32(reader.GetOrdinal("extra_lives")),
        reader.GetString(reader.GetOrdinal("cause_sequence")),
        TimeUtil.FromIso(reader.GetString(reader.GetOrdinal("saved_at"))));
}
