using System.Linq;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;
using Avalonia.Labs.Notifications;
using DailyTracker.Application.TitleBar;
using DailyTracker.Infrastructure;
using DailyTracker.Services.CredentialManager;
using DryIoc;
using NotificationChannel = Avalonia.Labs.Notifications.NotificationChannel;

namespace DailyTracker.Android;

[Activity(
    Label = "DailyTracker.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    Exported = true,
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation)]
[IntentFilter(new[] { Intent.ActionView },
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataSchemes = new[] { "dailytracker" },
    DataHosts = new[] { "auth" })]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        App.SetupContainer = container =>
        {
            container.RegisterMany<CredentialService>(reuse: Reuse.Singleton, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterInstanceMany(this, ifAlreadyRegistered: IfAlreadyRegistered.Replace);

        };

        var _builder = base.CustomizeAppBuilder(builder)
            .WithInterFont()
            .ConfigureFonts(fontManager => { fontManager.AddFontCollection(new SegoeFontCollection()); })
            .WithAppNotifications(this, new AppNotificationOptions()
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
                    new NotificationChannel("custom", "Send Notification with Custom Actions",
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