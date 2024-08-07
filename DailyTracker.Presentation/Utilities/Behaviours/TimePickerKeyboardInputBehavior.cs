using Windows.System;

namespace DailyTracker.Behaviours;

internal sealed class TimePickerKeyboardInputBehavior : Behavior<TimePicker>
{
    private enum CurrentTimePosition
    {
        Hour = 0,
        Minute = 1,
    }

    private int TimePickerPosition { get; set; } = 0;
    private int? TempTimeInput { get; set; } = null;

    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.PointerEntered += OnPointerEntered;
        AssociatedObject.KeyDown += OnKeyDown;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.PointerEntered -= OnPointerEntered;
        AssociatedObject.KeyDown -= OnKeyDown;
    }

    private void OnPointerEntered(object sender, PointerRoutedEventArgs e)
    {
        AssociatedObject.Focus(FocusState.Programmatic);
    }

    private CurrentTimePosition GetCurrentTimePosition()
    {
        return TimePickerPosition switch
        {
            < 2 => CurrentTimePosition.Hour,
            < 4 => CurrentTimePosition.Minute,
            _ => throw new NotImplementedException()
        };
    }

    private int GetMaxPosition()
    {
        return 3;
    }

    private void MoveToNextEven(bool invertDirection)
    {
        var maxPosition = GetMaxPosition() + 1;
        var invertFactor = invertDirection ? -1 : 1;

        if (TimePickerPosition % 2 != 0)
        {
            TimePickerPosition -= 1;
        }

        TimePickerPosition = (TimePickerPosition + invertFactor * 2) % maxPosition;

        if (TimePickerPosition < 0)
        {
            TimePickerPosition = maxPosition + TimePickerPosition;
        }
    }

    private void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        switch (e.Key)
        {
            case VirtualKey.Right:
                MoveToNextEven(AssociatedObject.FlowDirection == FlowDirection.RightToLeft);
                break;
            case VirtualKey.Left:
                MoveToNextEven(AssociatedObject.FlowDirection == FlowDirection.LeftToRight);
                break;
            case VirtualKey.Up:
                AddToCurrentPosition(false);
                break;
            case VirtualKey.Down:
                AddToCurrentPosition(true);
                break;
            default:
                if (!UpdateTempTimeInput())
                {
                    return;
                }
                break;
        }

        bool UpdateTempTimeInput()
        {
            var _intInput = GetIntForVirtualKey(e.OriginalKey);

            if (_intInput is null)
            {
                return false;
            }

            var newValue = TempTimeInput is null ? _intInput : (TempTimeInput * 10) + _intInput;

            var currentPosition = GetCurrentTimePosition();

            switch (currentPosition)
            {
                case CurrentTimePosition.Hour:
                    UpdateTempTime(newValue, _intInput, 24);

                    if (AssociatedObject.SelectedTime is null)
                    {
                        AssociatedObject.SelectedTime = new TimeSpan(TempTimeInput.Value, DateTime.Now.Minute, 0);
                    }
                    else
                    {
                        AssociatedObject.SelectedTime = new TimeSpan(TempTimeInput.Value, AssociatedObject.SelectedTime.Value.Minutes, 0);
                    }
                    break;
                case CurrentTimePosition.Minute:
                    UpdateTempTime(newValue, _intInput, 60);

                    if (AssociatedObject.SelectedTime is null)
                    {
                        AssociatedObject.SelectedTime = new TimeSpan(DateTime.Now.Hour, TempTimeInput.Value, 0);
                    }
                    else
                    {
                        AssociatedObject.SelectedTime = new TimeSpan(AssociatedObject.SelectedTime.Value.Hours, TempTimeInput.Value, 0);
                    }
                    break;
                default:
                    TempTimeInput = null;
                    break;
            }
            return true;
        }
    }

    private void UpdateTempTime(int? newValue, int? intInput, int max)
    {
        if (newValue < max)
        {
            TempTimeInput = newValue;
        }
        else
        {
            TempTimeInput = intInput;
        }
    }

    private void AddToCurrentPosition(bool invert)
    {
        var currentPosition = GetCurrentTimePosition();
        var adjustment = invert ? -1 : 1;

        switch (currentPosition)
        {
            case CurrentTimePosition.Hour:
                AssociatedObject.SelectedTime = AdjustTime(AssociatedObject.SelectedTime, 60 * adjustment);
                break;
            case CurrentTimePosition.Minute:
                AssociatedObject.SelectedTime = AdjustTime(AssociatedObject.SelectedTime, adjustment);
                break;
            default:
                break;
        }
    }

    private static TimeSpan AdjustTime(TimeSpan? time, int adjustmentInMinutes)
    {
        if (time == null)
        {
            return TimeSpan.Zero;
        }

        var totalMinutes = (int)time.Value.TotalMinutes;
        double adjustedMinutes = totalMinutes + adjustmentInMinutes;

        if (adjustedMinutes < 0)
        {
            adjustedMinutes += TimeSpan.FromDays(1).TotalMinutes;
        }

        return TimeSpan.FromMinutes(adjustedMinutes);
    }

    private static int? GetIntForVirtualKey(VirtualKey key)
    {
        if (key >= VirtualKey.Number0 && key <= VirtualKey.Number9)
        {
            return (int)key - (int)VirtualKey.Number0;
        }

        if (key >= VirtualKey.NumberPad0 && key <= VirtualKey.NumberPad9)
        {
            return (int)key - (int)VirtualKey.NumberPad0;
        }

        return null;
    }
}
