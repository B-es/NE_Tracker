using System;
using System.IO;
using System.Reflection;
using Microsoft.Data.Sqlite;

namespace NeTracker.Data;

public sealed class Database
{
    public const int SchemaVersion = 1;

    public Database(string path)
    {
        Path = path;
    }

    public string Path { get; }

    public void Initialize()
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
        using var connection = Open();
        var version = Convert.ToInt32(Scalar(connection, "PRAGMA user_version;"));
        if (version > SchemaVersion)
            throw new InvalidOperationException($"База создана более новой версией приложения (schema {version}).");
        if (version == 0)
        {
            using var command = connection.CreateCommand();
            command.CommandText = ReadSchema();
            command.ExecuteNonQuery();
            version = Convert.ToInt32(Scalar(connection, "PRAGMA user_version;"));
        }
        if (version != SchemaVersion)
            throw new InvalidOperationException($"Неподдерживаемая версия схемы: {version}");
    }

    public SqliteConnection Open(bool readOnly = false)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = Path,
            Mode = readOnly ? SqliteOpenMode.ReadOnly : SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared,
            Pooling = false,
        };
        var connection = new SqliteConnection(builder.ToString());
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys=ON; PRAGMA busy_timeout=5000;";
        command.ExecuteNonQuery();
        if (readOnly)
        {
            using var read = connection.CreateCommand();
            read.CommandText = "PRAGMA query_only=ON;";
            read.ExecuteNonQuery();
        }
        else
        {
            using var write = connection.CreateCommand();
            write.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=FULL;";
            write.ExecuteNonQuery();
        }
        return connection;
    }

    public SqliteTransaction BeginImmediate(SqliteConnection connection) =>
        connection.BeginTransaction(System.Data.IsolationLevel.Serializable, deferred: false);

    private static object? Scalar(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private static string ReadSchema()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = assembly.GetManifestResourceNames()
            .Single(n => n.EndsWith("001_initial.sql", StringComparison.Ordinal));
        using var stream = assembly.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
