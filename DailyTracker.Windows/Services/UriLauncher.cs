using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;
using DailyTracker.Base.Application.Services.Activation;
using WinRT.Interop;

namespace DailyTracker.Android.Services;
internal sealed class UriLauncher(IStartupControl startupControl) : Infrastructure.IocModules.UriLauncher(startupControl)
{
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int SW_RESTORE = 9;

    public override ValueTask BringSelfToFront(CancellationToken cancellationToken)
    {
        var hWnd = WindowNative.GetWindowHandle((Avalonia.Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow?.TryGetPlatformHandle()?.Handle);
        //ShowWindow(hWnd, SW_RESTORE);       // Restore if minimized
        SetForegroundWindow(hWnd);
        return base.BringSelfToFront(cancellationToken);
    }
}