using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Labs.Notifications;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Base.Application.Services.NotificationService;
using DailyTracker.Base.Application.Services.NotificationService.PushNotificationHelpers;
using DailyTracker.Controls;

namespace DailyTracker.Windows.Services;

internal sealed class NotificationServiceImpl(IDispatcherService dispatcherService) : SharedUI.Services.NotificationService.NotificationService
{
    private StyledElement? _rootControl;

    public override void UpdateRoot(object root)
    {
        if (root is not StyledElement rootControl)
        {
            return;
        }

        _rootControl = rootControl;
    }

    public override ValueTask ShowActionAsync(ActionNotification notification)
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

    public override ValueTask ShowPushNotificationAsync(PushNotification pushNotification)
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
    }
}