using System;
using Avalonia.Controls.ApplicationLifetimes;
using DailyTracker.Application.Services.WindowHandle;

namespace DailyTracker.Infrastructure.Services.WindowHandleService;

public sealed class WindowHandleService : IWindowHandleService
{
    public IntPtr GetWindowHandle()
    {
#if WINDOWS10_0_17763_0_OR_GREATER

        return (Avalonia.Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow?.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
#else
        return IntPtr.Zero;
#endif
    }
}