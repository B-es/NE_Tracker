using System;
using System.IO;
using NeTracker;
using NeTracker.Data;
using NeTracker.Services;

internal static class Program
{
    private static void Main()
    {
        var result = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "smoke-result.txt");
        try
        {
            SQLitePCL.Batteries_V2.Init();
            var root = Path.Combine(Path.GetTempPath(), "ne_tracker_smoke_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            var database = new Database(Path.Combine(root, "test.db"));
            database.Initialize();
            var repository = new Repository(database);
            var session = repository.CreateSession(TimeUtil.NowLocal(), "smoke");
            var attempt = repository.SaveAttempt(session.Id, TimeUtil.NowLocal(), 42, Stage.S, 1, "mo");
            if (attempt.Ordinal != 1 || attempt.CauseSequence != "MO") throw new Exception("attempt mismatch");
            if (repository.AttemptCount(session.Id) != 1) throw new Exception("count mismatch");
            repository.FinishSession(session.Id, TimeUtil.NowLocal(), "done");
            var summaries = repository.ListSessions();
            if (summaries.Count != 1 || summaries[0].BestStage != Stage.S) throw new Exception("summary mismatch");
            var backup = new BackupService(database, new AppPaths()).CreateBackup(Path.Combine(root, "backup.db"));
            if (!File.Exists(backup)) throw new Exception("backup missing");
            File.WriteAllText(result, "smoke ok: attempt=" + attempt.Ordinal + " sessions=" + summaries.Count);
        }
        catch (Exception ex)
        {
            File.WriteAllText(result, ex.ToString());
            Environment.ExitCode = 1;
        }
    }
}
