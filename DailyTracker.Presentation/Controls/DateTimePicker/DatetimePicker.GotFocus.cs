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

        textboxUpdateTimer.Tick += (sender, args) =>
        {
            if (!textChanged)
            {
                return;
            }

            if (shouldSkip)
            {
                shouldSkip = false;
                return;
            }

            TryExtractDatetimeFromTextbox(out var _, out var _);
            textChanged = false;
        };

        textboxUpdateTimer.Start();
    }
}