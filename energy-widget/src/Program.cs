using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace AntigravityEnergy;

public static class Program
{
    private const string PanelMutexName = @"Local\AntigravityEnergy.Panel.v1";
    private const string WatchMutexName = @"Local\AntigravityEnergy.Watch.v1";

    [STAThread]
    public static void Main(string[] args)
    {
        if (args.Contains("--export-preview"))
        {
            var snap = QuotaSnapshot.Sample();
            var ctx = TranscriptContextReader.ReadLatest();
            if (!ctx.HasData) ctx = ContextSnapshot.Sample();

            string outDir = Path.Combine(AppSettings.Root, "previews");
            var appPreview = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            EnergyWindow.ExportPreviews(
                snap,
                ctx,
                Path.Combine(outDir, "compact.png"),
                Path.Combine(outDir, "details.png"));
            appPreview.Shutdown();
            return;
        }

        if (args.Contains("--watch"))
        {
            RunHostWatcher();
            return;
        }

        if (args.Contains("--probe"))
        {
            var snap = QuotaProbe.FetchAsync().GetAwaiter().GetResult();
            var ctx = TranscriptContextReader.ReadLatest();
            string outPath = Path.Combine(AppSettings.Root, "state", "probe.json");
            Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
            File.WriteAllText(outPath, JsonSerializer.Serialize(new { snap, ctx }, new JsonSerializerOptions { WriteIndented = true }));
            return;
        }

        using var mutex = new Mutex(true, PanelMutexName, out bool isFirst);
        if (!isFirst) return;

        var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        app.DispatcherUnhandledException += (_, e) =>
        {
            try
            {
                string logDir = Path.Combine(AppSettings.Root, "state");
                Directory.CreateDirectory(logDir);
                File.AppendAllText(Path.Combine(logDir, "errors.log"), $"{DateTime.Now:s} {e.Exception}\n");
            }
            catch { }
            e.Handled = true;
        };

        app.Run(new EnergyWindow(AppSettings.Load()));
        mutex.ReleaseMutex();
    }

    /// <summary>
    /// Lightweight background watcher: automatically starts the energy bar whenever Antigravity.exe launches.
    /// </summary>
    private static void RunHostWatcher()
    {
        using var watchMutex = new Mutex(true, WatchMutexName, out bool isFirstWatcher);
        if (!isFirstWatcher) return;

        string? exePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(exePath)) return;

        bool wasHostRunning = false;
        bool firstCheck = true;
        while (true)
        {
            try
            {
                bool hostRunning = Process.GetProcessesByName("Antigravity").Length > 0;
                if (hostRunning && (firstCheck || !wasHostRunning))
                {
                    if (!IsPanelRunning())
                    {
                        Process.Start(new ProcessStartInfo(exePath) { UseShellExecute = true });
                    }
                }
                wasHostRunning = hostRunning;
                firstCheck = false;
            }
            catch { }
            Thread.Sleep(2500);
        }
    }

    private static bool IsPanelRunning()
    {
        if (Mutex.TryOpenExisting(PanelMutexName, out var existing))
        {
            existing.Dispose();
            return true;
        }
        return false;
    }
}
