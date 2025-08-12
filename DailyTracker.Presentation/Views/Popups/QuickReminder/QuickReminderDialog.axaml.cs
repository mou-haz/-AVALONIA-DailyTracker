using DailyTracker.MVVM.TitleBar.QuickReminders;

namespace DailyTracker.Views;

public sealed partial class QuickReminderDialog : StackPanel
{
    public QuickReminderDialog()
    {
        InitializeComponent();
    }

    public static readonly StyledProperty<QuickReminderData> DataProperty =
        AvaloniaProperty.Register<QuickReminderDialog, QuickReminderData>(nameof(Data));

    public QuickReminderData Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }
}