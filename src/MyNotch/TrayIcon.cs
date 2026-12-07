using System;
using System.Windows;
using System.Windows.Forms;

namespace MyNotch
{
    public class TrayIcon : IDisposable
    {
        private readonly System.Windows.Forms.NotifyIcon _notifyIcon;

        public TrayIcon()
        {
            _notifyIcon = new System.Windows.Forms.NotifyIcon
            {
                Icon = System.Drawing.SystemIcons.Application,
                Visible = true,
                Text = "MyNotch"
            };

            var menu = new System.Windows.Forms.ContextMenuStrip();
            var settingsItem = new System.Windows.Forms.ToolStripMenuItem("Settings");
            settingsItem.Click += (s, e) => System.Windows.MessageBox.Show("Settings coming soon.", "MyNotch");
            var exitItem = new System.Windows.Forms.ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) => Exit();
            menu.Items.Add(settingsItem);
            menu.Items.Add(exitItem);
            _notifyIcon.ContextMenuStrip = menu;
        }

        private void Exit()
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            System.Windows.Application.Current.Shutdown();
        }

        public void Dispose()
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
        }
    }
}
