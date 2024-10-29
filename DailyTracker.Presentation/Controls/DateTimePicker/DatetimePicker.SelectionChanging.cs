namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private void HandleSelectionChanging(int SelectionStart, int SelectionLength)
    {
        if (SelectionStart >= textbox.SelectionStart && SelectionStart < textbox.SelectionEnd)
        {
            return;
        }

        var adjustedFormat = AdjustedDisplayFormat;
        var selectedDistinct = adjustedFormat.Substring(SelectionStart, SelectionLength).Where(char.IsLetter).Distinct()
            .Count();

        switch (selectedDistinct)
        {
            case 1:
                return;
            case 0:
            {
                var toSelectBefore = FindFirstDifferentBeforeIndex(adjustedFormat, SelectionStart,
                    index => !char.IsLetter(adjustedFormat[index]));
                var toSelectAfter = FindFirstDifferentAfterIndex(adjustedFormat, SelectionStart,
                    index => !char.IsLetter(adjustedFormat[index]));

                // Handle selection based on the indexes found
                var toSelect = DetermineSelectionIndex(SelectionStart, toSelectBefore, toSelectAfter);
                if (toSelect < 0)
                {
                    return;
                }

                SelectForIndex(textbox, adjustedFormat, toSelect);
                return;
            }
        }

        return;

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

        static void SelectForIndex(TextBox textbox, string adjustedFormat, int toSelect)
        {
            toSelect = FindBeggining(adjustedFormat, toSelect);
            var end = FindSequenceEnd(adjustedFormat, toSelect) + 1;
            (textbox.SelectionStart, textbox.SelectionEnd) = (toSelect, end);
        }
    }
}