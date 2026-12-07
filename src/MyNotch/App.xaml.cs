using System;
using System.Threading;
using System.Windows;

namespace MyNotch
{
    public partial class App : System.Windows.Application
    {
        private Mutex? _mutex;
        private TrayIcon? _tray;

        protected override void OnStartup(System.Windows.StartupEventArgs e)
        {
            _mutex = new Mutex(true, "MyNotch_SingleInstance", out bool createdNew);
            if (!createdNew)
            {
                Shutdown();
                return;
            }
            AppSettings.Load();
            base.OnStartup(e);
            _tray = new TrayIcon();
            var window = new MainWindow();
            window.Show();
        }

        protected override void OnExit(System.Windows.ExitEventArgs e)
        {
            _mutex?.ReleaseMutex();
            _mutex?.Dispose();
            base.OnExit(e);
        }
    }
}
