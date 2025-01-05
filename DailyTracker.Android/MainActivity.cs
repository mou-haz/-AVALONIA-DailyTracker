using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Android.App;
using Android.Content.PM;

using Avalonia;
using Avalonia.Android;
using Avalonia.Labs.Notifications;
using DailyTracker.Application.TitleBar;
using DailyTracker.Infrastructure;
using NotificationChannel = Avalonia.Labs.Notifications.NotificationChannel;

namespace DailyTracker.Android;

[Activity(
    Label = "DailyTracker.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        var _builder = base.CustomizeAppBuilder(builder)
            .WithInterFont()
            .ConfigureFonts(fontManager => { fontManager.AddFontCollection(new SegoeFontCollection()); })
            .WithAppNotifications(this, new AppNotificationOptions()
            {
                Channels = new[]
                {
                    new NotificationChannel(TitlebarViewModel.alertsNotificationsKey, "Alerts")
                    {
                        Actions =
                        [
                            new NativeNotificationAction(TitlebarViewModel.alertsNotificationsKey,
                                TitlebarViewModel.alertsNotificationsKey),
                        ]
                    },
                    new NotificationChannel("custom", "Send Notification with Custom Actions",
                        Avalonia.Labs.Notifications.NotificationPriority.High),
                    new NotificationChannel("reply", "Send Notification with Reply Action",
                        Avalonia.Labs.Notifications.NotificationPriority.High)
                    {
                        Actions = new List<NativeNotificationAction>
                        {
                            new NativeNotificationAction("Reply", "reply")
                        }
                    },
                }
            });

        Services.NotificationService.NotificationService.UpdatePushNotifier(pushNotification =>
        {
            var notification = NativeNotificationManager.Current?.CreateNotification(pushNotification.Title);

            notification.Title = pushNotification.Title;
            notification.Message = pushNotification.Content;
            if (pushNotification.Buttons is not null)
            {
                notification.SetActions(pushNotification.Buttons.Select(
                        button => new NativeNotificationAction(button.ButtonContent,
                            button.Argument?.Key ?? string.Empty))
                    .ToList()
                    .AsReadOnly());
            }

            notification.Show();
            return ValueTask.CompletedTask;
        });
        
        return _builder;
    }
}