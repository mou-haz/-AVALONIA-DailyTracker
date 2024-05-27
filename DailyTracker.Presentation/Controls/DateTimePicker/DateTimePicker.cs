using Avalonia.Controls.Primitives;

namespace DailyTracker.Controls;

public sealed partial class DateTimePicker : TemplatedControl
{
    public DateTime? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }
    public static readonly StyledProperty<DateTime?> SelectedValueProperty = AvaloniaProperty.Register<DateTimePicker, DateTime?>(nameof(SelectedValue), null);

    public TimeSpan? Time
    {
        get => GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }
    public static readonly StyledProperty<TimeSpan?> TimeProperty = AvaloniaProperty.Register<DateTimePicker, TimeSpan?>(nameof(Time), DateTime.Now.TimeOfDay
       /* ,coerce: (sender, value) =>
        {
            var _sender = sender as DateTimePicker;

            return (_sender.MinimumValue is null || _sender.Date?.Date > _sender.MinimumValue?.Date || value > _sender.MinimumValue?.TimeOfDay)
            ? value
            : _sender.MinimumValue?.TimeOfDay;
        }*/);

    public DateTime? Date
    {
        get => GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    public static readonly StyledProperty<DateTime?> DateProperty = AvaloniaProperty.Register<DateTimePicker, DateTime?>(nameof(Date), DateTime.Now.Date
        /*,coerce: (sender, value) =>
        {
            var _sender = sender as DateTimePicker;

            return _sender.MinimumValue is null || value >= _sender.MinimumValue.Value.Date
            ? value
            : _sender.MinimumValue.Value.Date;
        }*/);

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<DateTimePicker, string>(nameof(Title), default(string));

    public DateTime? MinimumValue
    {
        get => GetValue(MinimumValueProperty);
        set => SetValue(MinimumValueProperty, value);
    }
    public static readonly StyledProperty<DateTime?> MinimumValueProperty = AvaloniaProperty.Register<DateTimePicker, DateTime?>(nameof(MinimumValue), null);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        switch (change.Property)
        {
            //case AvaloniaProperty e when e.Equals(MinimumValueProperty):
            //    if (change.NewValue is null)
            //    {
            //        return;
            //    }

            //    if (MinimumValue?.Date > Date)
            //    {
            //        Date = MinimumValue.Value.Date;
            //    }

            //    if (MinimumValue?.TimeOfDay > Time)
            //    {
            //        Time = MinimumValue.Value.TimeOfDay;
            //    }

            //    break;

            //case AvaloniaProperty e when e.Equals(DateProperty):
            //    if (Updating)
            //    {
            //        return;
            //    }

            //    if (Date is null)
            //    {
            //        SelectedValue = null;
            //    }

            //    Time ??= DateTime.Now.TimeOfDay;
            //    UpdateSelectedValue();
            //    break;

            //case AvaloniaProperty e when e.Equals(TimeProperty):
            //    if (Updating)
            //    {
            //        return;
            //    }
            //    UpdateSelectedValue();
            //    break;

            //case AvaloniaProperty e when e.Equals(SelectedValueProperty):
            //    if (SelectedValue is null)
            //    {
            //        Date = null;
            //        Time = null;
            //    }

            //    Date = SelectedValue?.Date;
            //    Time = SelectedValue?.TimeOfDay;

            //    break;
        }
    }

    private bool Updating = false;
    private void UpdateSelectedValue()
    {
        Updating = true;
        SelectedValue = new DateTime(Date?.Date.Ticks ?? 0 + Time?.Ticks ?? 0);
        Updating = false;
    }
}