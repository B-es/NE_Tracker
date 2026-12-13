using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Windows;

namespace NeTracker;

public partial class MainWindow
{
    private static bool IsElevated()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    /// <summary>
    /// Windows stops passing keystrokes to a process with a lower integrity
    /// level than the focused window, so an elevated game needs an elevated
    /// tracker. The hint stays hidden when the app already has the rights.
    /// </summary>
    private void UpdateElevationBar() =>
        ElevationBar.Visibility = IsElevated()
            ? Visibility.Collapsed
            : Visibility.Visible;

    private void Elevate_Click(object sender, RoutedEventArgs e)
    {
        var executable = Process.GetCurrentProcess().MainModule?.FileName;

        if (string.IsNullOrEmpty(executable))
        {
            ShowMessage(Loc.Tr("Не удалось определить путь к NE_Tracker."));
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = executable,
                WorkingDirectory = Path.GetDirectoryName(executable) ?? string.Empty,
                UseShellExecute = true,
                Verb = "runas"
            });

            Close();
        }
        catch (Win32Exception)
        {
            // The UAC prompt was dismissed; keep working in the current window.
        }
        catch (Exception exception)
        {
            ShowMessage(Loc.Format(
                "Не удалось перезапустить с правами администратора: {0}",
                exception.Message));
        }
    }
}
