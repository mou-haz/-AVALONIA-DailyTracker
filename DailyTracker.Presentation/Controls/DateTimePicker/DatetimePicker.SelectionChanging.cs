namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private int tempSelectionStart;
    private int tempSelectionEnd;
    private bool handlingSelectionChange;

    private void HandleSelectionEndChanged(AvaloniaPropertyChangedEventArgs eventArgs)
    {
        try
        {
            if (handlingSelectionChange || textbox?.Text?.Length is not > 0 || eventArgs.NewValue is not int newEnd)
            {
                return;
            }

            if (newEnd >= textbox.Text.Length)
            {
                newEnd = textbox.Text.Length - 1;
            }

            handlingSelectionChange = true;
            var start = GetSelectionStart();
            var newLength = GetSelectionLength(newEnd, start);

            HandleSelectionChanging(start, newLength);

            handlingSelectionChange = false;
            tempSelectionStart = textbox.SelectionStart;
            tempSelectionEnd = textbox.SelectionEnd;

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DateTimePicker] SelectionChanginEventHandlerEx: {ex.GetExceptionDescription()}");
        }

        int GetSelectionStart()
        {
            var i = textbox.SelectionStart;
            if (i >= textbox.Text.Length)
            {
                i = textbox.Text.Length - 1;
            }

            return i;
        }

        static int GetSelectionLength(int end, int start)
        {
            var length = end - start;
            if (length < 0)
            {
                length = 0;
            }

            return length;
        }
    }

    static int DetermineSelectionIndex(int selectedIndex, int toSelectBefore, int toSelectAfter)
    {
        if (toSelectBefore < 0)
        {
            return toSelectAfter;
        }

        if (toSelectAfter < 0)
        {
            return toSelectBefore;
        }

        return Math.Abs(toSelectBefore - selectedIndex) < Math.Abs(toSelectAfter - selectedIndex)
            ? toSelectBefore
            : toSelectAfter;
    }

    private void HandleSelectionChanging(int newSelectionStart, int newSelectionLength)
    {
        if (newSelectionStart >= tempSelectionStart && newSelectionStart < tempSelectionEnd)
        {
            return;
        }

        var adjustedFormat = AdjustedDisplayFormat;
        var selectedDistinct = adjustedFormat.Substring(newSelectionStart, newSelectionLength)
            .Where(char.IsLetter)
            .Distinct()
            .Count();

        switch (selectedDistinct)
        {
            case 1:
                return;
            case 0:
                SelectForIndex(textbox, adjustedFormat, newSelectionStart);
                break;
        }
    }

    static void SelectForIndex(TextBox _textbox, string _adjustedFormat, int toSelect)
    {
        toSelect = FindBeggining(_adjustedFormat, toSelect);
        var end = FindSequenceEnd(_adjustedFormat, toSelect) + 1;

        _textbox.SetCurrentValue(TextBox.SelectionStartProperty, toSelect);
        _textbox.SetCurrentValue(TextBox.SelectionEndProperty, end);
    }
}