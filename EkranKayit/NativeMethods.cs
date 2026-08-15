using System.Runtime.InteropServices;

namespace EkranKayit;
internal static class NativeMethods
{
    internal const int GWL_EXSTYLE = -20, WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;
    [DllImport("user32.dll", SetLastError = true)] internal static extern int GetWindowLong(nint hWnd, int nIndex);
    [DllImport("user32.dll", SetLastError = true)] internal static extern int SetWindowLong(nint hWnd, int nIndex, int newStyle);
}
