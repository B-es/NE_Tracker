using System;
using System.IO;
using NeTracker;
using NeTracker.Data;
using NeTracker.Hotkeys;
using NeTracker.Services;
using System.Linq;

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

            var controller = new AttemptController(session, new AttemptService(repository));
            controller.ToggleTimer();
            System.Threading.Thread.Sleep(20);
            controller.ToggleTimer();
            controller.SelectStage(Stage.S);
            controller.SelectLives(1);
            controller.AddCause(Cause.M);
            controller.ConfirmChain();
            if (!controller.CanSave) throw new Exception("confirmed chain must be saveable");
            controller.Backspace();
            if (controller.CanSave) throw new Exception("editing must unconfirm the chain");
            controller.AddCause(Cause.O);
            controller.ConfirmChain();
            var controlled = controller.Save() ?? throw new Exception("controller save failed");
            if (controlled.Ordinal != 2 || controlled.CauseSequence != "O") throw new Exception("controller attempt mismatch");
            if (repository.AttemptCount(session.Id) != 2) throw new Exception("controller count mismatch");
            var idleHotkeys = HotkeyMap.BindingsFor(AttemptPhase.Idle, null, true);
            if (!idleHotkeys.ContainsValue(HotkeyAction.DisableListener)) throw new Exception("decimal hotkey missing");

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
