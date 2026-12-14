using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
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

    public string ExportSessionsCsv(string destination)
    {
        var target = Path.GetFullPath(destination);
        var directory = Path.GetDirectoryName(target);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var temp = target + ".tmp";

        if (File.Exists(temp))
            File.Delete(temp);

        try
        {
            using (var writer = new StreamWriter(temp, false, new UTF8Encoding(true)))
            {
                writer.NewLine = "\r\n";
                writer.WriteLine("ID сессии;Начало сессии;Конец сессии;Статус;Попытка;Начало попытки;Длительность, с;Этап;Доп. жизни;Причины;Состояние до;Примечание;Сохранено");

                using var connection = _database.Open(readOnly: true);
                using var command = connection.CreateCommand();
                command.CommandText = """
                    SELECT s.id, s.started_at, s.ended_at, s.status,
                           a.ordinal, a.started_at, a.duration_s, a.stage,
                           a.extra_lives, a.cause_sequence,
                           s.pre_state, s.post_note, a.saved_at
                    FROM sessions s
                    LEFT JOIN attempts a ON a.session_id = s.id
                    ORDER BY s.started_at, s.id, a.ordinal;
                    """;

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var cells = new[]
                    {
                        reader.GetInt64(0).ToString(CultureInfo.InvariantCulture),
                        FormatTime(reader.GetString(1)),
                        reader.IsDBNull(2) ? string.Empty : FormatTime(reader.GetString(2)),
                        StatusText(reader.GetString(3)),
                        reader.IsDBNull(4) ? string.Empty : reader.GetInt32(4).ToString(CultureInfo.InvariantCulture),
                        reader.IsDBNull(5) ? string.Empty : FormatTime(reader.GetString(5)),
                        reader.IsDBNull(6) ? string.Empty : reader.GetInt32(6).ToString(CultureInfo.InvariantCulture),
                        reader.IsDBNull(7) ? string.Empty : StageText(reader.GetString(7)),
                        reader.IsDBNull(8) ? string.Empty : reader.GetInt32(8).ToString(CultureInfo.InvariantCulture),
                        reader.IsDBNull(9) ? string.Empty : CauseText(reader.GetString(9)),
                        reader.IsDBNull(10) ? string.Empty : reader.GetString(10),
                        reader.IsDBNull(11) ? string.Empty : reader.GetString(11),
                        reader.IsDBNull(12) ? string.Empty : FormatTime(reader.GetString(12))
                    };

                    writer.WriteLine(string.Join(";", cells.Select(Escape)));
                }
            }

            if (File.Exists(target))
                File.Delete(target);

            File.Move(temp, target);
            return target;
        }
        catch
        {
            if (File.Exists(temp))
                File.Delete(temp);

            throw;
        }
    }

    private static string FormatTime(string value)
    {
        try
        {
            return TimeUtil.FormatDateTime(TimeUtil.FromIso(value));
        }
        catch (FormatException)
        {
            return value;
        }
    }

    private static string StatusText(string status) => status switch
    {
        "active" => "активна",
        "completed" => "завершена",
        "recovered" => "восстановлена",
        _ => status
    };

    private static string StageText(string stage) =>
        stage == "P"
            ? (Loc.Current == UiLanguage.Ru ? "Р" : "H")
            : stage;

    private static string CauseText(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        var english = Loc.Current == UiLanguage.En;

        var causes = value.Select(c => c switch
        {
            'M' => english ? "M" : "М",
            'O' => english ? "O" : "О",
            'N' => english ? "N" : "Н",
            _ => c.ToString()
        });

        return string.Join("/", causes);
    }

    private static string Escape(string value) =>
        value.IndexOfAny(new[] { ';', '"', '\r', '\n' }) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;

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
