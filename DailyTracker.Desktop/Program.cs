using System;
using System.Diagnostics;
using System.IO;
using Avalonia;
using Avalonia.Labs.Notifications;
using Avalonia.Logging;
using CommunityToolkit.Mvvm.DependencyInjection;
using DailyTracker.Services.NotificationService;
using Serilog;

namespace DailyTracker.Desktop;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            var logService = Ioc.Default.GetService<ILogger>();
            logService.Error("APP UNHANDLED ERROR Message  \n \n Message \n \n Exception: {@ex}", ex);

            while (ex.InnerException is not null)
            {
                logService.Error("INNER:: \n \n Message {@Message} \n \n Data: {@Data}", ex.Message, ex.Data);
                ex = ex.InnerException;
            }
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        var appBuilder = AppBuilder
            .Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .WithAppNotifications(new AppNotificationOptions()
            {
                // Channels =
                // [
                //     new NotificationChannel(TitlebarViewModel.alertsNotificationsKey, "alerts",
                //         NotificationPriority.High)
                // ],
                AppIcon = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\app_icon.png",
                AppName = "DailyTracker",
                // Is required for Packaged project, optional for the rest.
                ComActivatorGuidOverride = Guid.Parse("E65896FF-25B4-46A9-83DF-FAF57B587C5B")
            });

        NotificationService.UpdateBadgeNotifier(TaskbarBadgeHelper.HandleBadgeNotification);
        
#if DEBUG
        Logger.Sink = new DebugLogSink(LogEventLevel.Warning);
#endif

        return appBuilder;
    }
}