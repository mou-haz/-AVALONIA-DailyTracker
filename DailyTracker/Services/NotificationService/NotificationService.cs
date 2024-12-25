using Avalonia;
using CommunityToolkit.Mvvm.Input;
using DailyTracker.Base.Application.Services.NotificationService;
using DailyTracker.Controls;

namespace DailyTracker.Services.NotificationService;

public class NotificationService : INotificationService
{
    private readonly IDispatcherService _dispatcherService;
    private StyledElement? _rootControl;

    public NotificationService(IDispatcherService dispatcherService)
    {
        _dispatcherService = dispatcherService;

        notificationFlyout.Closing += (sender, args) =>
        {
            args.Cancel = NotificationControl.IsNotificationRunning;

            if (!args.Cancel)
            {
                //notificationTimer?.Stop();
                //NotificationControl.ActualProgress = 2;
            }
        };
    }

    private static readonly TimeSpan notificationDuration = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan progressBarUpdateInterval = TimeSpan.FromMilliseconds(100);

    private static readonly Flyout notificationFlyout = new()
    {
        ShowMode = FlyoutShowMode.Transient,
    };

    private NotificationControl? _notificationControl;

    private NotificationControl NotificationControl
    {
        get
        {
            _notificationControl ??= new()
            {
                CloseCommand = new RelayCommand(ResetNotification)
            };

            return _notificationControl;
        }
    }

    public void UpdateRoot(object root)
    {
        if (root is not StyledElement rootControl)
        {
            return;
        }

        _rootControl = rootControl;
    }

    public ValueTask ShowActionAsync(ActionNotification notification)
    {
        var mainContent = _rootControl;
        return new ValueTask(_dispatcherService.InvokeAsync(() => SetupNotificationFlyout(mainContent, notification)));
    }

    private void ResetNotification()
    {
        _notificationControl.CloseNotification();
        notificationFlyout.Hide();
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
        return ValueTask.CompletedTask;
    }
}