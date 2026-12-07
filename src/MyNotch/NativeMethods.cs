using System;
using System.Runtime.InteropServices;

namespace MyNotch
{
    internal static class NativeMethods
    {
        // GetWindowLong retrieves information about the specified window.
        [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        // SetWindowLong changes an attribute of the specified window.
        [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
    }
}
