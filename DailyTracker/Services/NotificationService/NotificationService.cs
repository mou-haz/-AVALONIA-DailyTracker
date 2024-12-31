using Avalonia;
using Avalonia.Labs.Notifications;
using CommunityToolkit.Mvvm.Input;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Base.Application.Services.NotificationService;
using DailyTracker.Controls;

namespace DailyTracker.Services.NotificationService;

public class NotificationService(IDispatcherService dispatcherService) : INotificationService
{
    private StyledElement? _rootControl;
    private static Func<BadgeNotification,ValueTask>? _badgeNotifier;

    public void UpdateRoot(object root)
    {
        if (root is not StyledElement rootControl)
        {
            return;
        }

        _rootControl = rootControl;
    }

    public static void UpdateBadgeNotifier(Func<BadgeNotification, ValueTask> badgeNotifier)
    {
        _badgeNotifier = badgeNotifier;
    }

    public ValueTask ShowActionAsync(ActionNotification notification)
    {
        var mainContent = _rootControl;
        return new ValueTask(dispatcherService.InvokeAsync(() => SetupNotificationFlyout(mainContent, notification)));
    }

    private void SetupNotificationFlyout(StyledElement mainContent, ActionNotification notification)
    {
        if (mainContent is NotificationControl nofControl)
        {
            nofControl.ShowNotification(notification);
        }
    }

    public ValueTask ShowPushNotificationAsync(PushNotification pushNotification)
    {
        var notification = NativeNotificationManager.Current?.CreateNotification(pushNotification.Title);

        notification.Title = pushNotification.Title;
        notification.Message = pushNotification.Content;
        if (pushNotification.Buttons is not null)
        {
            notification.SetActions(pushNotification.Buttons.Select(
                    button => new NativeNotificationAction(button.ButtonContent, button.Argument?.Key ?? string.Empty))
                .ToList()
                .AsReadOnly());
        }

        notification.Show();
        return ValueTask.CompletedTask;
    }

    public ValueTask ShowBadgeNotification(BadgeNotification notification) => _badgeNotifier?.Invoke(notification) ?? ValueTask.CompletedTask;
}