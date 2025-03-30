using Avalonia.Controls;
using Avalonia.Labs.Notifications;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;
using DailyTracker.Base.Application.Services.NotificationService;
using DailyTracker.Base.Application.Services.NotificationService.PushNotificationHelpers;

namespace DailyTracker.TESTING.NotificationsTest;

public partial class NotificationsTest : UserControl
{
    private INotificationService _notificationService = Ioc.Default.GetService<INotificationService>();

    public NotificationsTest()
    {
        InitializeComponent();
        InitializeNotificationManager();
    }

    private void InitializeNotificationManager()
    {
        var manager = NativeNotificationManager.Current;
        if (manager != null)
        {
            manager.NotificationCompleted += OnNotificationInvoked;
        }
    }

    private void OnNotificationInvoked(object? sender, NativeNotificationCompletedEventArgs e)
    {
    }

    [RelayCommand]
    private void ShowNotification()
    {
        _notificationService.ShowPushNotificationAsync(
            new PushNotification(
                "some Tiele",
                "TestContent",
                [
                    new PushNotificationButtonSettings("Content,", new("ActionTag", "Val")),
                    new PushNotificationButtonSettings("Content 2,", new("ActionTag2", "Val")),
                ]));
    }
}