using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;
using Avalonia.Labs.Notifications;
using DailyTracker.Services;
using DailyTracker.Core.Services.CloudBackup.DriveService;
using DailyTracker.Infrastructure;
using DailyTracker.MVVM.TitleBar;
using DailyTracker.Services.CredentialManager;
using DryIoc;
using NotificationChannel = Avalonia.Labs.Notifications.NotificationChannel;

namespace DailyTracker;

[Activity(
    Label = "DailyTracker",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    Exported = true,
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation)]
[IntentFilter([Intent.ActionView],
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataScheme = "com.dailytrackerapp")]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);

        var uri = intent.Data;
        if (uri != null)
        {
            var isIt = uri.Scheme == "dailytracker" && uri.Host == "auth";
            var code = uri.GetQueryParameter("code");

            AndroidDriveAuthHelper.OnAuthResponseReceived(code);
        }

        Debug.WriteLine("DailyTracker", $"OnNewIntent called with URI: {intent?.DataString}, Cat: {intent?.Categories}, Action: {intent?.Action}, Flags: {intent?.Flags}");
        Console.WriteLine("DailyTracker", $"OnNewIntent called with URI: {intent?.DataString}, Cat: {intent?.Categories}, Action: {intent?.Action}, Flags: {intent?.Flags}");
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        App.SetupContainer = container =>
        {
            container.RegisterMany<CredentialService>(reuse: Reuse.Singleton, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterMany<AndroidDriveAuthHelper>(reuse: Reuse.Transient, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterMany<UriLauncher>(reuse: Reuse.Transient, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
            container.RegisterInstanceMany(this, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
        };

        var _builder = base.CustomizeAppBuilder(builder)
            .WithInterFont()
            .ConfigureFonts(fontManager =>
            {
                fontManager.AddFontCollection(new SegoeFontCollection());
                fontManager.AddFontCollection(new CairoFontCollection());
            })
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
                    new NotificationChannel("1001", "Send Notification with Custom Actions",
                        Avalonia.Labs.Notifications.NotificationPriority.High),
                    new NotificationChannel("reply", "Send Notification with Reply Action",
                        Avalonia.Labs.Notifications.NotificationPriority.High)
                    {
                        Actions = [new NativeNotificationAction("Reply", "reply")]
                    }
                ]
            });

        DailyTracker.Services.NotificationService.NotificationService.UpdatePushNotifier(pushNotification =>
        {
            var notification = NativeNotificationManager.Current?.CreateNotification(pushNotification.Title);

            if (notification is not null)
            {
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
            }

            return ValueTask.CompletedTask;
        });

        return _builder;
    }
}