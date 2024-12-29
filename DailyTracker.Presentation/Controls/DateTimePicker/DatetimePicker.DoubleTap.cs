namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private void HandleDoubleTap(object? sender, TappedEventArgs e)
    {
        string format;
        if (isEditFormat)
        {
            format = DisplayFormat;
            isEditFormat = false;
        }
        else
        {
            format = EditFormat;
            isEditFormat = true;
        }

        textbox.Text = SelectedValue?.ToString(format);
    }
}