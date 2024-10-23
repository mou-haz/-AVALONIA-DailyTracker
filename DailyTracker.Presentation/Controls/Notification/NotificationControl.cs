using Avalonia.Controls.Metadata;
using DailyTracker.Base.Application.Services.NotificationService;

namespace DailyTracker.Controls;

[PseudoClasses(":animating", ":notanimating")]
public sealed partial class NotificationControl : TemplatedControl
{
    private static readonly string ANIMATING_VisualState = "animating";

    private BaseNotificationManager NotificationManager { get; set; }

    public NotificationControl()
    {
        UpdateNotificationManager();
#pragma warning disable IDE0200
        // so it is bound to action that will invoke NM, not the action in NM instance itself ,
        //will be invoked correctly even if i update the notification manager
        CloseCommand ??= new RelayCommand(() => NotificationManager.CloseNotification());
#pragma warning disable IDE0200
    }

    private void UpdateNotificationManager()
    {
        var behavior = StackingBehavior;

        switch (behavior)
        {
            case StackingBehavior.FirstInFirstOut:
                if (NotificationManager is not FIFO_NM)
                {
                    NotificationManager = new FIFO_NM(this);
                }

                break;
            case StackingBehavior.LastInFirstOut:
                if (NotificationManager is not LIFO_NM)
                {
                    NotificationManager = new LIFO_NM(this);
                }

                break;
        }
    }

    private void UpdateProgress(double newProgress)
    {
        RectangleExtensions.SetNormalizedProgress(animationRectangle, newProgress);
    }

    public bool IsNotificationRunning => NotificationManager.IsNotificationRunning;

    public void ShowNotification(ActionNotification notification)
    {
        NotificationManager.ShowNotification(notification);
    }

    public void CloseNotification()
    {
        NotificationManager.CloseNotification();
    }

    private async void StartAnimation(TimeSpan duration)
    {
        //reset
        RectangleExtensions.SetNormalizedProgress(animationRectangle, 0);

        //update will be done by listening to progressChanged Event
    }

    private void UpdateContent(ActionNotification notification)
    {
        NotificationItem = notification;
    }

    private void Pause()
    {
        mainGrid.IsVisible = false;
    }

    private void Resume()
    {
        mainGrid.IsVisible = true;
    }

    public static FuncMultiValueConverter<object, IBrush> NotificationSeverityToBackgroundBrushConverter = new(
        args =>
        {
            var argArray = args.AsArray();

            if (argArray.Length < 5 || argArray[0] is not NotificationSeverity severity ||
                argArray[1] is not IBrush successBrush ||
                argArray[2] is not IBrush informationBrush ||
                argArray[3] is not IBrush warningBrush ||
                argArray[4] is not IBrush errorBrush)
            {
                return null;
            }

            return severity switch
            {
                NotificationSeverity.Success => successBrush,
                NotificationSeverity.Information => informationBrush,
                NotificationSeverity.Warning => warningBrush,
                NotificationSeverity.Error => errorBrush,
                _ => throw new ArgumentOutOfRangeException()
            };
        });
}