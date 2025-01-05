using DailyTracker.Application.Common.Services.TimeConverterService;

namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private WeakEventListener<DateTimePicker, object?, PointerWheelEventArgs>? weakWheelListener;

    private WeakEventListener<DateTimePicker, object?, PointerWheelEventArgs> WeakWheelListener =>
        weakWheelListener ??= new(this)
        {
            OnEventAction = HandleWheelScrolled
        };

    private static void HandleWheelScrolled(DateTimePicker instance, object? sender, PointerWheelEventArgs args)
    {
        return;
        var props = args.GetCurrentPoint(instance.textbox!);

        var underPointerIndex = instance.GetIndexFromPoint(props.Position);

        if (underPointerIndex is not null)
        {
            var adjustedFormat = instance.GetAdjustedFormat;
           
            var toSelectBefore = FindFirstDifferentBeforeIndex(adjustedFormat, underPointerIndex.Value,
                index => !char.IsLetter(adjustedFormat[index]));
            var toSelectAfter = FindFirstDifferentAfterIndex(instance.AdjustedDisplayFormat, underPointerIndex.Value,
                index => !char.IsLetter(adjustedFormat[index]));

            // Handle selection based on the indexes found
            var toSelect = DetermineSelectionIndex(underPointerIndex.Value, toSelectBefore, toSelectAfter);
            if (toSelect < 0)
            {
                return;
            }

            instance.SelectForIndex(instance.AdjustedDisplayFormat, underPointerIndex.Value);
        }

        var delta = args.Delta.Y;

        instance.UpdateSelectedValue(instance.textbox!, delta > 0 ? 1 : -1);
    }

    private int? GetIndexFromPoint(Point point)
    {
        // for (var index = 0; index < textbox!.Text.Length; index++)
        // {
        //     var charRect = textbox!.GetRectFromCharacterIndex(index, true);
        //     if (charRect.Contains(point))
        //     {
        //         return index;
        //     }
        // }

        return null;
    }

    private WeakEventListener<TextBox, object, KeyEventArgs>? keydownWeakListener;

    private WeakEventListener<TextBox, object, KeyEventArgs> KeydownWeakListener => keydownWeakListener ??= new(textbox)
    {
        OnEventAction = (instance, sender, args) => { HandleKeydown(sender as TextBox, args); }
    };

    private void HandleKeydown(TextBox instance, KeyEventArgs args)
    {
        try
        {
            if (HandleNowEmptyModifiers(args))
            {
                return;
            }

            switch (args.Key)
            {
                case Key.Down:
                    UpdateSelectedValue(instance, -1);
                    args.Handled = true;
                    break;
                case Key.Up:
                    UpdateSelectedValue(instance, 1);
                    args.Handled = true;
                    break;

                case Key.Right:
                    var bfr = instance.SelectionStart;
                    TryMoveNext(instance);
                    var aftr = instance.SelectionStart;
                    args.Handled = true;

                    if (bfr == aftr)
                    {
                        
                    }
                    break;

                case Key.Left:
                    TryMoveBefore(instance);
                    args.Handled = true;
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DatetimePicker] keydownWeakListener ERROR: {ex.GetExceptionDescription()}");
        }
    }

    private bool HandleNowEmptyModifiers(KeyEventArgs args)
    {
        if (args.KeyModifiers is not KeyModifiers.Control)
        {
            return false;
        }

        switch (args.Key)
        {
            case Key.N:
                SelectedValue = DateTime.Now;
                return true;
            case Key.E:
                if (AllowNullInput)
                {
                    SelectedValue = null;
                }

                return true;
        }

        return false;
    }

    private void TryMoveNext(TextBox instance)
    {
        if (textChanged)
        {
            TryExtractDatetimeFromTextbox(out var _, out var _);
        }

        if (SelectedValue is null)
        {
            SelectedValue = DateTime.Now;
            //adjustedDisplayFormat will be readjusted after updating value
            var adjustedDisplayFormat = GetAdjustedFormat;
            (instance.SelectionStart, int length) =
                GetNewSelectRange(-1, adjustedDisplayFormat);

            instance.SelectionEnd = instance.SelectionStart + length;
        }
        else
        {
            var currentSelectedIndex = Math.Max(instance.SelectionStart, instance.SelectionEnd) - 1;
            var adjustedDisplayFormat = GetAdjustedFormat;
            (instance.SelectionStart, int length) =
                GetNewSelectRange(currentSelectedIndex, adjustedDisplayFormat);

            instance.SelectionEnd = instance.SelectionStart + length;
        }
    }

    private void TryMoveBefore(TextBox instance)
    {
        if (textChanged)
        {
            TryExtractDatetimeFromTextbox(out var _, out var _);
        }

        int newIndex;
        int newLength;

        if (SelectedValue is null)
        {
            SelectedValue = DateTime.Now;
            //adjustedDisplayFormat will be readjusted after updating value
            var adjustedDisplayFormatReverse = string.Concat(GetAdjustedFormat.Reverse());
            (newIndex, newLength) = GetNewSelectRange(-1, adjustedDisplayFormatReverse);
        }
        else
        {
            var currentSelectedIndexReverse = instance.Text.Length - instance.SelectionStart - 1;
            var adjustedDisplayFormatReverse = string.Concat(GetAdjustedFormat.Reverse());
            (newIndex, newLength) = GetNewSelectRange(currentSelectedIndexReverse,
                adjustedDisplayFormatReverse);
        }

        //correct reversing
        instance.SelectionStart = instance.Text.Length - newIndex - newLength;
        instance.SelectionEnd = instance.SelectionStart + newLength;
    }

    private void UpdateSelectedValue(TextBox instance, int toAdd)
    {
        var selectedIndex = instance.SelectionStart;
        var newValue = TryExtractDatetimeFromTextbox(out var result, out var resultFormat) && result is not null
            ? result.Value
            : SelectedValue ?? DateTime.Now;

        var adjustedDisplayFormat = GetAdjustedDisplayFormat(resultFormat, newValue);

        var datetimeCharInFormat = adjustedDisplayFormat[selectedIndex];

        var selectedPart = GetDatetimePartFromAbbrev(datetimeCharInFormat);

        if (selectedPart is null)
        {
            return;
        }

        newValue = selectedPart switch
        {
            DateTimePart.Year => newValue.AddYears(toAdd),
            DateTimePart.Month => newValue.AddMonths(toAdd),
            DateTimePart.Day => newValue.AddDays(toAdd),
            DateTimePart.Hour => newValue.AddHours(toAdd),
            DateTimePart.Minute => newValue.AddMinutes(toAdd),
            DateTimePart.Second => newValue.AddSeconds(toAdd),
            DateTimePart.AmPm => newValue.Hour < 12
                ? newValue.AddHours(Math.Abs(toAdd) * 12)
                : newValue.AddHours(Math.Abs(toAdd) * -12),
            _ => throw new NotImplementedException("[DatetimePicker] selected picker index not handled")
        };

        SelectedValue = newValue;
        var afterFormat = GetAdjustedFormat;

        var newSimilarNearbyIndex = FindClosestIndex(afterFormat, datetimeCharInFormat, selectedIndex);
        var newStart = FindBeggining(afterFormat, newSimilarNearbyIndex);
        instance.SelectionStart = newStart;
        instance.SelectionEnd = FindSequenceEnd(afterFormat, newStart) + 1;
    }

    private static DateTimePart? GetDatetimePartFromAbbrev(char datetimeCharInFormat) => datetimeCharInFormat switch
    {
        'y' => DateTimePart.Year,
        'M' or alternativeMonthChar => DateTimePart.Month,
        'd' or alternativeDayChar => DateTimePart.Day,
        'h' or 'H' => DateTimePart.Hour,
        'm' => DateTimePart.Minute,
        's' => DateTimePart.Second,
        't' or alternativeAmPmChar => DateTimePart.AmPm,
        _ => null
    };

    private static int FindClosestIndex(string source, char toLookFor, int reference)
    {
        var firstIndex = ReferenceIsValidIndex(source, reference, toLookFor) ? reference : source.IndexOf(toLookFor);
        while (true)
        {
            var currentIndex = source.IndexOf(toLookFor, firstIndex + 1);

            //if no longer find indices return firstIndex
            if (currentIndex < 0)
            {
                return firstIndex;
            }

            //if currentIndex is moving away from reference than return firstIndex, otherwise we are moving closer to reference and can keep looking
            if (DistanceFromReferenceForIndex(currentIndex) > DistanceFromReferenceForIndex(firstIndex))
            {
                return firstIndex;
            }

            firstIndex = currentIndex;
        }

        static bool ReferenceIsValidIndex(string source, int reference, char toLookFor) =>
            source.Length > reference && reference >= 0 && source[reference] == toLookFor;

        int DistanceFromReferenceForIndex(int currentIndex) => Math.Abs(currentIndex - reference);
    }
}