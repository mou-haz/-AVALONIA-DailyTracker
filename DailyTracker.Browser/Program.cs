using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Labs.Notifications;
using DailyTracker;
using DailyTracker.Infrastructure;

[assembly: SupportedOSPlatform("browser")]

internal sealed partial class Program
{
    private static Task Main(string[] args)
    {
        SQLitePCL.Batteries.Init();

        return BuildAvaloniaApp()
            .StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder
            .Configure<App>()
            .WithInterFont()
            .ConfigureFonts(fontManager => { fontManager.AddFontCollection(new SegoeFontCollection()); })
            /*.WithAppNotifications(new AppNotificationOptions()
            {
                AppIcon = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\app_icon.png",
                AppName = "DailyTracker"
            })*/;
}