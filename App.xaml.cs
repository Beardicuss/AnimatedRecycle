using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using System.Drawing;
using System.Windows.Forms;
using Application = System.Windows.Application;

namespace RecycleGoblin
{
    /// <summary>
    /// RecycleGoblin - Animated Recycle Bin Icon Replacer
    /// </summary>
    public partial class App : Application
    {
        private RecycleWatcher? watcher;
        private DispatcherTimer? timer;
        private NotifyIcon? trayIcon;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Get paths to icons and animation frames
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string emptyIconPath = Path.Combine(baseDir, "Assets", "SkullFrames", "frame_000.png");
            string fullIconPath = Path.Combine(baseDir, "Assets", "SkullFrames", "frame_035.png");
            string framesFolder = Path.Combine(baseDir, "Assets", "SkullFrames");

            // Initialize the RecycleWatcher with animation support
            watcher = new RecycleWatcher(emptyIconPath, fullIconPath, framesFolder);

            // Set up system tray icon
            SetupTrayIcon();

            // Set initial icon state
            watcher.Refresh();

            // Start monitoring timer (checks every 500ms)
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += (_, __) => watcher?.Refresh();
            timer.Start();

            // Hide the main window since we're running in the background
            if (MainWindow != null)
            {
                MainWindow.ShowInTaskbar = false;
                MainWindow.WindowState = WindowState.Minimized;
                MainWindow.Hide();
            }
        }

        private void SetupTrayIcon()
        {
            trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Visible = true,
                Text = "RecycleGoblin - Animated Recycle Bin"
            };

            // Create context menu for tray icon
            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Show Window", null, (s, e) => MainWindow?.Show());
            contextMenu.Items.Add("Exit", null, (s, e) => Shutdown());
            
            trayIcon.ContextMenuStrip = contextMenu;
            trayIcon.DoubleClick += (s, e) => MainWindow?.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // Clean up
            timer?.Stop();
            watcher?.Cleanup();
            trayIcon?.Dispose();
            base.OnExit(e);
        }
    }
}
