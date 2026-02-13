using System;
using System.Linq;
using System.Threading.Tasks;
using Android.App;
using Android.OS;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using Avalonia.Labs.Notifications;
using DailyTracker.Infrastructure;
using DailyTracker.MVVM.TitleBar;
using DailyTracker.Services;
using DailyTracker.Services.CredentialManager;
using DryIoc;
using Java.Interop;
using NotificationChannel = Avalonia.Labs.Notifications.NotificationChannel;

namespace DailyTracker;

[Application]
public sealed class AndroidApp(IntPtr javaReference, JniHandleOwnership transfer)
    : AvaloniaAndroidApplication<App>(javaReference, transfer)
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        App.SetupContainer = container =>
        {
            container.RegisterMany<CredentialService>(reuse: Reuse.Singleton,
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterMany<AndroidDriveAuthHelper>(reuse: Reuse.Transient,
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterMany<UriLauncher>(reuse: Reuse.Transient,
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterMany<AndroidDriveSecrets>(reuse: Reuse.Transient,
                ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterInstanceMany(this, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
        };

        builder = base.CustomizeAppBuilder(builder)
            .WithInterFont()
            .ConfigureFonts(fontManager =>
            {
                fontManager.AddFontCollection(new SegoeFontCollection());
                fontManager.AddFontCollection(new CairoFontCollection());
            })
            .WithAppNotifications(this, new AppNotificationOptions
            {
                Channels =
                [
                    new NotificationChannel(TitlebarViewModel.AlertsNotificationsKey, "Alerts")
                    {
                        Actions =
                        [
                            new NativeNotificationAction(TitlebarViewModel.AlertsNotificationsKey,
                                TitlebarViewModel.AlertsNotificationsKey),
                        ]
                    },
                    new NotificationChannel("1001", "Send Notification with Custom Actions",
                        Avalonia.Labs.Notifications.NotificationPriority.High),
                    new NotificationChannel("reply", "Send Notification with Reply Action",
                        Avalonia.Labs.Notifications.NotificationPriority.High)
                    {
                        Actions = [new NativeNotificationAction("Reply", "reply")]
                    }
                ]
            });

        Services.NotificationService.NotificationService.UpdatePushNotifier(pushNotification =>
        {
            var notification = NativeNotificationManager.Current?.CreateNotification(pushNotification.Title);

            if (notification is not null)
            {
                notification.Title = pushNotification.Title;
                notification.Message = pushNotification.Content;
                if (pushNotification.Buttons is not null)
                {
                    notification.SetActions(pushNotification.Buttons.Select(button => new NativeNotificationAction(
                            button.ButtonContent,
                            button.Argument?.Key ?? string.Empty))
                        .ToList()
                        .AsReadOnly());
                }

                notification.Show();
            }

            return ValueTask.CompletedTask;
        });

        return builder;
    }
}