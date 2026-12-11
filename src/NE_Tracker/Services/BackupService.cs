using System;
using System.IO;
using NeTracker.Data;

namespace NeTracker.Services;

public sealed class BackupService
{
    private readonly Database _database;
    private readonly AppPaths _paths;

    public BackupService(Database database, AppPaths paths)
    {
        _database = database;
        _paths = paths;
    }

    public string CreateBackup(string? destination = null)
    {
        var target = string.IsNullOrWhiteSpace(destination)
            ? Path.Combine(_paths.BackupsDir, $"ne_tracker_{DateTime.Now:yyyyMMdd_HHmmss}.db")
            : Path.GetFullPath(destination);
        if (Directory.Exists(target))
            target = Path.Combine(target, $"ne_tracker_{DateTime.Now:yyyyMMdd_HHmmss}.db");
        if (string.Equals(Path.GetFullPath(target), Path.GetFullPath(_database.Path), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя перезаписать активную базу резервной копией");
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        var temp = target + ".tmp";
        if (File.Exists(temp)) File.Delete(temp);
        try
        {
            using (var source = _database.Open())
            using (var command = source.CreateCommand())
            {
                command.CommandText = "VACUUM INTO $path;";
                command.Parameters.AddWithValue("$path", temp);
                command.ExecuteNonQuery();
            }
            Verify(temp);
            if (File.Exists(target)) File.Delete(target);
            File.Move(temp, target);
            return target;
        }
        catch
        {
            if (File.Exists(temp)) File.Delete(temp);
            throw;
        }
    }

    private static void Verify(string path)
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA integrity_check;";
        if (Convert.ToString(command.ExecuteScalar()) != "ok")
            throw new InvalidOperationException("Резервная копия не прошла проверку целостности");
    }
}
