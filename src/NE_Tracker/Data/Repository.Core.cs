using System;
using Microsoft.Data.Sqlite;

namespace NeTracker.Data;

public partial class Repository
{
    private readonly Database _database;

    public Repository(Database database) => _database = database;

    public Session? GetActiveSession()
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM sessions WHERE status='active' LIMIT 1;";
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadSession(reader) : null;
    }

    public Session GetSession(long id)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM sessions WHERE id=$id;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            throw new NotFoundException("Сессия не найдена");
        return ReadSession(reader);
    }

    private static Session ReadSession(SqliteDataReader reader) => new(
        reader.GetInt64(reader.GetOrdinal("id")),
        TimeUtil.FromIso(reader.GetString(reader.GetOrdinal("started_at"))),
        reader.IsDBNull(reader.GetOrdinal("ended_at"))
            ? null
            : TimeUtil.FromIso(reader.GetString(reader.GetOrdinal("ended_at"))),
        reader.GetString(reader.GetOrdinal("pre_state")),
        reader.GetString(reader.GetOrdinal("post_note")),
        reader.GetString(reader.GetOrdinal("status")) switch
        {
            "active" => SessionStatus.Active,
            "completed" => SessionStatus.Completed,
            "recovered" => SessionStatus.Recovered,
            var value => throw new RepositoryException($"Неизвестный статус сессии: {value}"),
        });
}
