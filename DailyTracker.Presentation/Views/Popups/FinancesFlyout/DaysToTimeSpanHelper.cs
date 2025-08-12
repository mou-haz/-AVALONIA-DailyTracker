namespace DailyTracker.Views;

public sealed partial class DaysToTimeSpanHelper : AvaloniaObject
{
    public static StyledProperty<double> DaysProperty =
        AvaloniaProperty.Register<DaysToTimeSpanHelper, double>(nameof(Days));

    public double Days
    {
        get => GetValue(DaysProperty);
        set => SetValue(DaysProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == DaysProperty)
        {
            OnDaysChanged(Days);
        }

        base.OnPropertyChanged(change);
    }

    private void OnDaysChanged(double value)
    {
        Value = TimeSpan.FromDays(value);
        Description = TimeConverterService.Instance.GetStringFromTimeSpan(Value);
        Expected = DateTime.Now.AddDays(value).ToString("yy MMM dd hh:mmt");
    }

    public static StyledProperty<TimeSpan> ValueProperty =
        AvaloniaProperty.Register<DaysToTimeSpanHelper, TimeSpan>(nameof(Value));

    public TimeSpan Value
    {
        get => GetValue(ValueProperty);
        private set => SetValue(ValueProperty, value);
    }

    public static StyledProperty<string> DescriptionProperty =
        AvaloniaProperty.Register<DaysToTimeSpanHelper, string>(nameof(Description));

    public string Description
    {
        get => GetValue(DescriptionProperty);
        private set => SetValue(DescriptionProperty, value);
    }

    public static StyledProperty<string> ExpectedProperty =
        AvaloniaProperty.Register<DaysToTimeSpanHelper, string>(nameof(Expected));

    public string Expected
    {
        get => GetValue(ExpectedProperty);
        private set => SetValue(ExpectedProperty, value);
    }
}