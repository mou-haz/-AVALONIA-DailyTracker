using DailyTracker.Base.Application.Services.NotificationService;

namespace DailyTracker.Controls;

public sealed partial class NotificationControl 
{
    #region CloseCommand
    /// <summary>
    /// executed when close button clicked
    /// </summary>
    public ICommand CloseCommand
    {
        get => GetValue(CloseCommandProperty);
        set => SetValue(CloseCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> CloseCommandProperty =
        AvaloniaProperty.Register<Controls.NotificationControl, ICommand>(
            nameof(CloseCommand));
    #endregion

    #region NotificationItem
    /// <summary>
    /// current content of notification control
    /// </summary>
    public ActionNotification NotificationItem
    {
        get => GetValue(NotificationItemProperty);
        private set => SetValue(NotificationItemProperty, value);
    }

    public static readonly StyledProperty<ActionNotification> NotificationItemProperty =
        AvaloniaProperty.Register<Controls.NotificationControl, ActionNotification>(
            nameof(NotificationItem));
    #endregion

    #region StackingBehavior
    /// <summary>
    /// determines how new notifications are handled <br/>
    /// <see cref="StackingBehavior.FirstInFirstOut"/>: when a notification is shown it's shown to completion, if a new notification is sent it will be queued behind current one <br/>
    /// <see cref="StackingBehavior.LastInFirstOut"/>: when a notification is shown, if a new notification is sent it will be queued first overriding current one, and current one will be pushed back in the queue <br/>
    /// </summary>
    public StackingBehavior StackingBehavior
    {
        get => GetValue(StackingBehaviorProperty);
        set => SetValue(StackingBehaviorProperty, value);
    }

    public static readonly StyledProperty<StackingBehavior> StackingBehaviorProperty =
        AvaloniaProperty.Register<Controls.NotificationControl, StackingBehavior>(nameof(StackingBehavior),
            StackingBehavior.LastInFirstOut);
    #endregion

    #region DefaultDuration
    /// <summary>
    /// default duration if not configured for notificationItem <br/>
    /// Default is 10 seconds
    /// </summary>
    public TimeSpan DefaultDuration
    {
        get => GetValue(DefaultDurationProperty);
        set => SetValue(DefaultDurationProperty, value);
    }

    public static readonly StyledProperty<TimeSpan> DefaultDurationProperty =
        AvaloniaProperty.Register<Controls.NotificationControl, TimeSpan>(nameof(DefaultDuration),
            TimeSpan.FromSeconds(10));
    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == StackingBehaviorProperty)
        {
            UpdateNotificationManager();
        }
        base.OnPropertyChanged(change);
    }
}

public enum StackingBehavior
{
    FirstInFirstOut,
    LastInFirstOut
}