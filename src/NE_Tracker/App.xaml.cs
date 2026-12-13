using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Data.Sqlite;
using NeTracker.Data;
using NeTracker.Services;

namespace NeTracker;

public partial class App : Application
{
    public static AppPaths Paths { get; private set; } = null!;
    public static Database Database { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandled;
        try
        {
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            SQLitePCL.Batteries_V2.Init();
            Paths = new AppPaths();
            Loc.Initialize(Paths.DataDir);
            EventManager.RegisterClassHandler(
                typeof(Window),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler((sender, _) => Loc.Apply((Window)sender)));
            Database = new Database(Paths.DatabasePath);
            Database.Initialize();
            var repository = new Repository(Database);
            var window = new MainWindow(repository,
                new SessionService(repository),
                new AttemptService(repository),
                new BackupService(Database, Paths),
                Paths);
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "ne_tracker_csharp_error.log"), ex.ToString());
            MessageBox.Show($"Не удалось запустить NE_Tracker:\n{ex.Message}", "NE_Tracker", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        File.WriteAllText(Path.Combine(Path.GetTempPath(), "ne_tracker_csharp_error.log"), e.Exception.ToString());
        MessageBox.Show($"Ошибка NE_Tracker:\n{e.Exception.Message}", "NE_Tracker", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
