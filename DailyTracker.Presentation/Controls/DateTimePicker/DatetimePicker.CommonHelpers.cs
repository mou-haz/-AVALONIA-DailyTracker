using System.Globalization;

namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private static int FindBeggining(string source, int index)
    {
        if (index < 0 || index >= source.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index),
                "[DatetimePicker] FindBeggining: Index is out of range.");
        }

        var reference = source[index];
        while (index > 0 && source[index - 1] == reference)
        {
            index--;
        }

        return index;
    }

    private static int FindSequenceEnd(string source, int index)
    {
        var maxIndex = source.Length - 1;
        if (index < 0 || index > maxIndex)
        {
            throw new ArgumentOutOfRangeException(nameof(index),
                "[DatetimePicker] FindSequenceEnd: Index is out of range.");
        }

        var reference = source[index];
        while (index < maxIndex && source[index + 1] == reference)
        {
            index++;
        }

        return index;
    }

    private static int FindFirstDifferentAfterIndex(string source, int index, Func<int, bool> notDesiredPredicate)
    {
        var maxIndex = source.Length - 1;
        if (index < 0 || index > maxIndex)
        {
            throw new ArgumentOutOfRangeException(nameof(index),
                "[DatetimePicker] FindFirstDifferentAfterIndex: Index is out of range.");
        }

        while (index < maxIndex && notDesiredPredicate(index))
        {
            index++;
        }

        if (index == maxIndex && notDesiredPredicate(index))
        {
            return -1;
        }

        return index;
    }

    private static int FindFirstDifferentBeforeIndex(string source, int index, Func<int, bool> notDesiredPredicate)
    {
        var minIndex = 0;
        if (index < minIndex || index > source.Length - 1)
        {
            throw new ArgumentOutOfRangeException(nameof(index),
                "[DatetimePicker] FindFirstDifferentBeforeIndex: Index is out of range.");
        }

        while (index > minIndex && notDesiredPredicate(index))
        {
            index--;
        }

        if (index == minIndex && notDesiredPredicate(index))
        {
            return -1;
        }

        return index;
    }

    private static (int, int) GetNewSelectRange(int currentSelectedIndex, string adjustedDisplayFormat)
    {
        if (string.IsNullOrWhiteSpace(adjustedDisplayFormat))
        {
            return (0, 0);
        }

        if (currentSelectedIndex < 0)
        {
            return (0, FindSequenceEnd(adjustedDisplayFormat, 0) + 1);
        }

        var nextIndexAfterPart = FindFirstDifferentAfterIndex(adjustedDisplayFormat,
            currentSelectedIndex, ShouldIgnoreFunc(adjustedDisplayFormat, currentSelectedIndex));
        nextIndexAfterPart = nextIndexAfterPart < 0
            ? 0
            : FindBeggining(adjustedDisplayFormat, nextIndexAfterPart);

        var length = FindSequenceEnd(adjustedDisplayFormat, nextIndexAfterPart) - nextIndexAfterPart + 1;

        return (nextIndexAfterPart, length);

        static Func<int, bool> ShouldIgnoreFunc(string source, int targetIndex)
        {
            return toTestIndex =>
            {
                if (toTestIndex == targetIndex)
                {
                    return true;
                }

                var target = source[targetIndex];
                return (source[toTestIndex] == target &&
                        (toTestIndex == 0 || source[toTestIndex - 1] == target)) ||
                       !char.IsLetter(source[toTestIndex]);
            };
        }
    }

    private bool TryExtractDatetimeFromTextbox(out DateTime? result, out string format)
    {
        var displayFormat = DisplayFormat;
        format = displayFormat;
        var sourceString = textbox.Text;

        //handle empty string
        if (AllowNullInput && string.IsNullOrWhiteSpace(sourceString))
        {
            result = null;
            return true;
        }

        //first try parsing using the defined format
        if (DateTime.TryParseExact(sourceString, displayFormat, CultureInfo.CurrentCulture, DateTimeStyles.None,
                out var _result))
        {
            result = _result;
            return true;
        }

        //if failed, try to parse any value
        //TODO: the format return in this case, is the defined format, not the parsed one?, for now, text is updated to match defined format
        if (DateTime.TryParse(sourceString, out _result))
        {
            result = _result;
            //TODO: rethink this design
            //trying to keep selection in same index, however, difference in length between formats will result in different part being selected.
            var tempSelectionIndex = textbox.SelectionStart;
            var tempSelectionEnd = textbox.SelectionEnd;

            textbox.Text = result.Value.ToString(displayFormat);

            textbox.SelectionStart = tempSelectionIndex;
            textbox.SelectionEnd = tempSelectionEnd;
            return true;
        }

        //if all failed, reset to last valid value
        result = SelectedValue;
        textbox.Text = result?.ToString(displayFormat);
        return false;
    }
}