using DailyTracker.MVVM.Finances.ViewModels.Flyout;

namespace DailyTracker.Views;

public sealed partial class WalletSnoozeHelperWrapper : AvaloniaObject
{
    public static readonly StyledProperty<long> IdProperty =
        AvaloniaProperty.Register<WalletSnoozeHelperWrapper, long>(nameof(Id));

    public long Id
    {
        get => GetValue(IdProperty);
        set => SetValue(IdProperty, value);
    }
    
    public static readonly StyledProperty<TimeSpan> SnoozeProperty =
        AvaloniaProperty.Register<WalletSnoozeHelperWrapper, TimeSpan>(nameof(Snooze));

    public TimeSpan Snooze
    {
        get => GetValue(SnoozeProperty);
        set => SetValue(SnoozeProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IdProperty)
        {
            Value.Id = Id;
        }
        else if (change.Property == SnoozeProperty)
        {
            Value.Snooze = Snooze;
        }

        base.OnPropertyChanged(change);
    }

    public WalletSnoozeHelper Value { get; } = new();
}