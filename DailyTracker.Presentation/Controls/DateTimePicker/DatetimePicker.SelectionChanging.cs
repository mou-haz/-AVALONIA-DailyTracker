namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private int tempSelectionStart;
    private int tempSelectionEnd;

    private void HandleSelectionChanging(int newSelectionStart, int newSelectionLength)
    {
        if (newSelectionStart >= tempSelectionStart && newSelectionStart < tempSelectionEnd)
        {
            return;
        }

        var adjustedFormat = GetAdjustedFormat;
        var selectedDistinct = adjustedFormat.Substring(newSelectionStart, newSelectionLength)
            .Where(char.IsLetter)
            .Distinct()
            .Count();

        switch (selectedDistinct)
        {
            case 1:
                return;
            case 0:
                if (newSelectionStart == textbox.Text.Length)
                {
                    SelectForIndex(adjustedFormat, textbox.Text.Length - 1);
                }
                else
                {
                    var toSelectBefore = FindFirstDifferentBeforeIndex(adjustedFormat, newSelectionStart,
                        index => !char.IsLetter(adjustedFormat[index]));
                    var toSelectAfter = FindFirstDifferentAfterIndex(adjustedFormat, newSelectionStart,
                        index => !char.IsLetter(adjustedFormat[index]));

                    // Handle selection based on the indexes found
                    var toSelect = DetermineSelectionIndex(newSelectionStart, toSelectBefore, toSelectAfter);
                    if (toSelect < 0)
                    {
                        return;
                    }

                    SelectForIndex(adjustedFormat, toSelect);
                }

                break;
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

    void SelectForIndex(string _adjustedFormat, int toSelect)
    {
        toSelect = FindBeggining(_adjustedFormat, toSelect);
        var end = FindSequenceEnd(_adjustedFormat, toSelect) + 1;

        textbox.SetCurrentValue(TextBox.SelectionStartProperty, toSelect);
        textbox.SetCurrentValue(TextBox.SelectionEndProperty, end);
    }

    private void HandlePointerPressed(object? sender, PointerReleasedEventArgs e)
    {
        try
        {
            if (textbox.Text?.Length is 0 or null)
            {
                return;
            }

            (var start, var end) = textbox.SelectionStart < textbox.SelectionEnd
                ? (textbox.SelectionStart, textbox.SelectionEnd)
                : (textbox.SelectionEnd, textbox.SelectionStart);

            var length = end - start;

            if (CheckIfInsideOldSelection(e.GetCurrentPoint(textbox)))
            {
                return;
            }

            HandleSelectionChanging(start, length);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DatetimePicker], \n ex: {ex.GetExceptionDescription()}");
        }
    }

    private bool CheckIfInsideOldSelection(PointerPoint point)
    {
        return false;
        //var maxIndex = textbox.Text.Length - 1;

        //var startIndex = Math.Min(textbox.SelectionStart, maxIndex);
        //var start = textbox.GetRectFromCharacterIndex(startIndex, true);

        //var endIndex = Math.Min(startIndex + textbox.SelectionLength, maxIndex);
        //var end = textbox.GetRectFromCharacterIndex(endIndex, true);

        //return point.Position.X >= start.X && point.Position.X <= end.X && point.Position.Y >= start.Y &&
        //       point.Position.Y <= end.Y;
    }
}