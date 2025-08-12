using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using WinRT.Interop;

namespace DailyTracker.Android.Services;
internal sealed class UriLauncher : Infrastructure.IocModules.UriLauncher
{
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int SW_RESTORE = 9;

    public override ValueTask BringSelfToFront(CancellationToken cancellationToken)
    {
        var hWnd = WindowNative.GetWindowHandle(App.GetTopLevel()?.TryGetPlatformHandle()?.Handle);
        //ShowWindow(hWnd, SW_RESTORE);       // Restore if minimized
        SetForegroundWindow(hWnd);
        return base.BringSelfToFront(cancellationToken);
    }
}