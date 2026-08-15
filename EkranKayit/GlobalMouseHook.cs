using System.Diagnostics;
using System.Runtime.InteropServices;

namespace EkranKayit;

public sealed class GlobalMouseHook : IDisposable
{
    private const int WH_MOUSE_LL = 14, WM_LBUTTONDOWN = 0x0201, WM_LBUTTONUP = 0x0202, WM_MOUSEMOVE = 0x0200;
    private readonly TimeSpan _holdTime; private readonly Action<System.Drawing.Point> _begin; private readonly Action<System.Drawing.Point> _move; private readonly Action _end;
    private HookProc? _callback; private nint _hook; private Stopwatch? _watch; private bool _leftDown, _drawing;
    public GlobalMouseHook(TimeSpan holdTime, Action<System.Drawing.Point> begin, Action<System.Drawing.Point> move, Action end) { _holdTime = holdTime; _begin = begin; _move = move; _end = end; }
    public void Start() { _callback = HookCallback; _hook = SetWindowsHookEx(WH_MOUSE_LL, _callback, GetModuleHandle(null), 0); if (_hook == 0) throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error()); }
    private nint HookCallback(int code, nint wParam, nint lParam)
    {
        if (code >= 0)
        {
            var data = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam); var point = new System.Drawing.Point(data.pt.x, data.pt.y); var message = (int)wParam;
            if (message == WM_LBUTTONDOWN) { _leftDown = true; _drawing = false; _watch = Stopwatch.StartNew(); }
            else if (message == WM_MOUSEMOVE && _leftDown)
            {
                if (!_drawing && _watch?.Elapsed >= _holdTime) { _drawing = true; _begin(point); }
                if (_drawing) _move(point);
            }
            else if (message == WM_LBUTTONUP && _leftDown) { if (_drawing) _end(); _leftDown = _drawing = false; _watch = null; }
        }
        return CallNextHookEx(_hook, code, wParam, lParam);
    }
    public void Dispose() { if (_hook != 0) UnhookWindowsHookEx(_hook); _hook = 0; _callback = null; }
    private delegate nint HookProc(int code, nint wParam, nint lParam);
    [StructLayout(LayoutKind.Sequential)] private struct POINT { public int x, y; }
    [StructLayout(LayoutKind.Sequential)] private struct MSLLHOOKSTRUCT { public POINT pt; public uint mouseData, flags, time; public nint dwExtraInfo; }
    [DllImport("user32.dll", SetLastError = true)] private static extern nint SetWindowsHookEx(int idHook, HookProc callback, nint module, uint threadId);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool UnhookWindowsHookEx(nint hook);
    [DllImport("user32.dll")] private static extern nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] private static extern nint GetModuleHandle(string? moduleName);
}
