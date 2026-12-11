using System;
using System.IO;

namespace NeTracker.Services;

public sealed class AppPaths
{
    public AppPaths()
    {
        var overrideDir = Environment.GetEnvironmentVariable("NE_TRACKER_DATA_DIR");
        DataDir = string.IsNullOrWhiteSpace(overrideDir)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NE_Tracker")
            : Path.GetFullPath(overrideDir);
        Directory.CreateDirectory(DataDir);
        LogsDir = Path.Combine(DataDir, "logs");
        BackupsDir = Path.Combine(DataDir, "backups");
        Directory.CreateDirectory(LogsDir);
        Directory.CreateDirectory(BackupsDir);

        var overrideDb = Environment.GetEnvironmentVariable("NE_TRACKER_DB");
        DatabasePath = string.IsNullOrWhiteSpace(overrideDb)
            ? Path.Combine(DataDir, "ne_tracker.db")
            : Path.GetFullPath(overrideDb);
    }

    public string DataDir { get; }
    public string LogsDir { get; }
    public string BackupsDir { get; }
    public string DatabasePath { get; }
}
