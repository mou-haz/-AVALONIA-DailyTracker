namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private void HandleTextboxLosingFocus(object sender, RoutedEventArgs args)
    {
        var _textbox = (TextBox)sender;
        textboxUpdateTimer.Stop();
        textboxUpdateTimer = null;

        if (string.IsNullOrWhiteSpace(_textbox.Text))
        {
            SelectedValue = null;
        }
        else if (TryExtractDatetimeFromTextbox(out var result, out var _) && SelectedValue != result)
        {
            SelectedValue = result;
        }
    }
}