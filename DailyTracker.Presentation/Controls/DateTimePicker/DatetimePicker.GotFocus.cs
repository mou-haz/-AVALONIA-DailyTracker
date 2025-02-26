using DailyTracker.Base.Domain.Common.EventListener;

namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private const int TEXTBOX_UpdateInterval_InMilliseconds = 250;
    private DispatcherTimer textboxUpdateTimer;

    private void HandleTextboxFocus(object sender, RoutedEventArgs args)
    {
        textboxUpdateTimer = new DispatcherTimer()
        {
            Interval = TimeSpan.FromMilliseconds(TEXTBOX_UpdateInterval_InMilliseconds)
        };

        textboxUpdateTimer.Tick += WeakUpdateTimerTickListener.OnEvent;
        textboxUpdateTimer.Start();
    }

    private WeakEventListener<DateTimePicker, object?, object>? _weakUpdateTimerTickListener;

    private WeakEventListener<DateTimePicker, object?, object> WeakUpdateTimerTickListener =>
        _weakUpdateTimerTickListener ??=
            new(this)
            {
                OnEventAction = (instance, _, _) =>
                {
                    if (!instance.textChanged)
                    {
                        return;
                    }

                    if (instance.shouldSkip)
                    {
                        instance.shouldSkip = false;
                        return;
                    }

                    if (instance.TryExtractDatetimeFromTextbox(out var newValue, out var _))
                    {
                        SelectedValue = newValue;
                    }

                    instance.textChanged = false;
                },
            };
}