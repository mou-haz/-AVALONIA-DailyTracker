using DailyTracker.Base.Application.Services.NotificationService;

namespace DailyTracker.Controls;

public sealed class StateInfoBadge : TemplatedControl
{
    #region Severity

    public NotificationSeverity? Severity
    {
        get => GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    public static readonly StyledProperty<NotificationSeverity?> SeverityProperty =
        AvaloniaProperty.Register<Controls.StateInfoBadge, NotificationSeverity?>(
            nameof(Severity));

    #endregion
}