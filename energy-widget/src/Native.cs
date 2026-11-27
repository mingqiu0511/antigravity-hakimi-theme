using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AntigravityEnergy;

public static class Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Rect
    {
        public int Left, Top, Right, Bottom;
        public int Width => Right - Left;
        public int Height => Bottom - Top;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Point
    {
        public int X, Y;
    }

    public delegate bool EnumProc(IntPtr hwnd, IntPtr data);

    public const int GwlExStyle = -20;
    public const long WsExToolWindow = 0x00000080L;
    public const long WsExNoActivate = 0x08000000L;
    public static readonly IntPtr HwndTopMost = new(-1);
    public static readonly IntPtr HwndNoTopMost = new(-2);
    public const uint SwpNoSize = 0x0001;
    public const uint SwpNoMove = 0x0002;
    public const uint SwpNoActivate = 0x0010;

    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr p);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out Rect r);
    [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out Rect r);
    [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref Point p);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int ht, uint flags);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] public static extern IntPtr GetWindowLongPtr(IntPtr h, int n);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] public static extern IntPtr SetWindowLongPtr(IntPtr h, int n, IntPtr value);

    public static Rect ClientRect(IntPtr h)
    {
        GetClientRect(h, out var r);
        var p = new Point();
        ClientToScreen(h, ref p);
        return new Rect { Left = p.X, Top = p.Y, Right = p.X + r.Width, Bottom = p.Y + r.Height };
    }

    public static bool IsAntigravityWindow(IntPtr h)
    {
        if (h == IntPtr.Zero || !IsWindowVisible(h)) return false;
        GetWindowThreadProcessId(h, out var pid);
        if (pid == 0) return false;
        try
        {
            using var p = Process.GetProcessById((int)pid);
            if (!string.Equals(p.ProcessName, "Antigravity", StringComparison.OrdinalIgnoreCase)) return false;
            GetWindowRect(h, out var r);
            return r.Width >= 600 && r.Height >= 400;
        }
        catch
        {
            return false;
        }
    }

    public static IntPtr FindHost(IntPtr preferred = default)
    {
        var fg = GetForegroundWindow();
        if (IsAntigravityWindow(fg)) return fg;
        if (preferred != IntPtr.Zero && IsWindow(preferred) && IsWindowVisible(preferred)) return preferred;

        IntPtr found = IntPtr.Zero;
        EnumWindows((h, _) =>
        {
            if (!IsAntigravityWindow(h)) return true;
            found = h;
            return h != fg;
        }, IntPtr.Zero);
        return found;
    }

    public static void MakeToolWindow(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return;
        long ex = GetWindowLongPtr(hwnd, GwlExStyle).ToInt64();
        SetWindowLongPtr(hwnd, GwlExStyle, new IntPtr(ex | WsExToolWindow));
    }
}
