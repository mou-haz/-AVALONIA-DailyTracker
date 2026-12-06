using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Labs.Notifications;
using Avalonia.Logging;
using CommunityToolkit.Mvvm.DependencyInjection;
using DailyTracker.Infrastructure.Services.WindowHandleService;
using DailyTracker.Services.CredentialManager;
using DailyTracker.SharedUI;
using DailyTracker.SharedUI.Strings;
using DailyTracker.Windows.Services;
using DryIoc;
using Serilog;

namespace DailyTracker.Desktop;

class Program
{
    private static bool double_click_timer_running;
    private static bool double_clicked;
    private const int doubleClickTimeInMs = 150;

    private static CompactWindow TrayWindow => field ??= new CompactWindow(null);

    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            var builder = BuildAvaloniaApp();
            builder.StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            var logService = Ioc.Default.GetService<ILogger>();
            logService?.Error("APP UNHANDLED ERROR Message  \n \n Message \n \n Exception: {@ex}", ex);

            while (ex.InnerException is not null)
            {
                logService?.Error("INNER:: \n \n Message {@Message} \n \n Data: {@Data}", ex.Message, ex.Data);
                ex = ex.InnerException;
            }
        }
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        App.SetupContainer = static container =>
        {
            container.SetupDailyTrackerForWindows();

            container.RegisterMany<NotificationServiceImpl>(
                reuse: Reuse.Singleton,
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);

            container.RegisterMany<WindowHandleService>(
                reuse: Reuse.Singleton,
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);
        };

        var appBuilder = AppBuilder
            .Configure<App>()
            .UsePlatformDetect()
            .WithInterFont();

        appBuilder
            .WithAppNotifications(new AppNotificationOptions
            {
                AppIcon = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName) + "\app_icon.png",
                AppName = "DailyTracker",
                ComActivatorGuidOverride = Guid.Parse("E65896FF-25B4-46A9-83DF-FAF57B587C5B")
            });

        App.AfterSetup = app =>
        {
            app.AttachDeveloperTools();
            
            if (app.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime
                {
                    MainWindow: { } mainWindow
                })
            {
                Win32Properties.AddWndProcHookCallback(mainWindow, (_, msg, param, _, ref _) =>
                {
                    WinApi.HandlePowerMsg(msg, param);
                    return IntPtr.Zero;
                });
                //mainWindow.Activated += OnMainWindowActivated;
                mainWindow.PropertyChanged += OnMainWindowPropertyChanged;
            }
        };

#if DEBUG
        //Logger.Sink = new DebugLogSink(LogEventLevel.Warning);
#endif

        return appBuilder;
    }

    private static void OnMainWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not Window window ||
            e.Property != Window.WindowStateProperty)
        {
            return;
        }

        if (window.WindowState is WindowState.Minimized)
        {
            window.Hide();
            TrayIcon ??= GetTrayIcon(window);
            TrayIcon.CreateTaskbarIcon();
            TrayIcon.ModifyTaskbarIcon(WinApi.LoadHIconFromAsset("Assets/avatar.ico"), Resources.AppName);
        }
    }

    private static WindowsTrayIcon? TrayIcon { get; set; }

    private static WindowsTrayIcon GetTrayIcon(Window window)
    {
        var newTrayIcon = new WindowsTrayIcon(WinApi.LoadHIconFromAsset("Assets/avatar.ico"), Resources.AppName)
        {
            RightClick = point =>
            {
                if (window.TryGetPlatformHandle() is not { } platformHandle)
                {
                    return;
                }

                var hMenu = WinApi.CreatePopupMenu();
                WinApi.AppendMenu(hMenu, 0x0000, 1, Resources.OpenWindow);
                WinApi.AppendMenu(hMenu, 0x0000, 2, Resources.Exit);

                var cmd = WinApi.TrackPopupMenu(hMenu, 0x0100, point.X, point.Y, 0, platformHandle.Handle, IntPtr.Zero);

                switch (cmd)
                {
                    case 1:
                        WinApi.SetForegroundWindow(platformHandle.Handle);
                        break;
                    case 2:
                        Environment.Exit(0);
                        break;
                }
            },

            LeftClick = async void (point) =>
            {
                if (double_click_timer_running)
                {
                    return;
                }

                // start timer for detecting single or double click
                double_click_timer_running = true;
                double_clicked = false;

                await Task.Delay(doubleClickTimeInMs);
                double_click_timer_running = false;

                if (double_clicked)
                {
                    return;
                }

                TrayWindow.SetFlyoutAppearPosition(point);
                TrayWindow.Show();

                (Avalonia.Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
                    ?.MainWindow = TrayWindow;
            },

            LeftDoubleClick = _ =>
            {
                double_clicked = true;
                window.Activate();
                (Avalonia.Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
                    ?.MainWindow = window;
                window.Show();
                window.WindowState = WindowState.Maximized;
                TrayIcon?.RemoveTaskbarIcon();
            }
        };

        return newTrayIcon;
    }

    private static void OnMainWindowActivated(object? sender, EventArgs e)
    {
        if (sender is not Window window)
        {
            return;
        }

        (Avalonia.Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            ?.MainWindow = window;
        window.Show();
        window.WindowState = WindowState.Maximized;
        TrayIcon?.RemoveTaskbarIcon();
    }
}