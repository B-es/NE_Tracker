using System;
using System.IO;

namespace NeTracker.Services;

public sealed class AppPaths
{
    public AppPaths()
    {
        var overrideDir = Environment.GetEnvironmentVariable("NE_TRACKER_DATA_DIR");
        var portable = File.Exists(Path.Combine(AppContext.BaseDirectory, "portable.txt"));
        DataDir = !string.IsNullOrWhiteSpace(overrideDir)
            ? Path.GetFullPath(overrideDir)
            : portable
                ? Path.Combine(AppContext.BaseDirectory, "data")
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NE_Tracker");
        Directory.CreateDirectory(DataDir);
        LogsDir = Path.Combine(DataDir, "logs");
        BackupsDir = Path.Combine(DataDir, "backups");
        Directory.CreateDirectory(LogsDir);
        Directory.CreateDirectory(BackupsDir);

        var overrideDb = Environment.GetEnvironmentVariable("NE_TRACKER_DB");
        DatabasePath = string.IsNullOrWhiteSpace(overrideDb)
            ? Path.Combine(DataDir, "ne_tracker.db")
            : Path.GetFullPath(overrideDb);
        HotkeysPath = Path.Combine(DataDir, "hotkeys.ini");
    }

    public string DataDir { get; }
    public string LogsDir { get; }
    public string BackupsDir { get; }
    public string DatabasePath { get; }
    public string HotkeysPath { get; }
}
