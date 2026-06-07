namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private void HandleTextboxLosingFocus(object sender, RoutedEventArgs args)
    {
        if (isEditFormat)
        {
            isEditFormat = false;
        }

        if (textboxUpdateTimer is not null)
        {
            textboxUpdateTimer.Tick -= WeakUpdateTimerTickListener.OnEvent;
            textboxUpdateTimer.Stop();
            textboxUpdateTimer = null;
        }

        var _textbox = (TextBox)sender;
        if (string.IsNullOrWhiteSpace(_textbox.Text))
        {
            SelectedValue = null;
        }
        else if (TryExtractDatetimeFromTextbox(out var result, out var _) && SelectedValue != result)
        {
            SelectedValue = result?;
        }
    }
}