using Windows.System;

namespace DailyTracker.Behaviours;

internal sealed class DatePickerKeyboardInputBehavior : Behavior<DatePicker>
{
    //TODO: Those are aligned with the datepicker orientation for month,day,year. 
    //they don't seem to be changeable
    private enum CurrentDatePosition
    {
        Month = 0,
        Day = 1,
        Year = 2,
    }

    private int DatePickerPosition { get; set; } = 0;
    private int? TempDateInput { get; set; } = null;

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.PointerEntered += OnPointerEntered;
        AssociatedObject.KeyDown += OnKeyDown;
    }

    private void OnPointerEntered(object sender, PointerRoutedEventArgs e)
    {
        AssociatedObject.Focus(FocusState.Programmatic);
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.PointerEntered -= OnPointerEntered;
        AssociatedObject.KeyDown -= OnKeyDown;
    }

    private CurrentDatePosition GetCurrentDatePosition()
    {
        var result = DatePickerPosition / 2;

        if (!AssociatedObject.MonthVisible)
        {
            result++;
        }

        if (!AssociatedObject.DayVisible && result > 0)
        {
            result++;
        }

        return (CurrentDatePosition)result;
    }

    private int GetMaxPosition()
    {
        var result = 5;

        if (!AssociatedObject.MonthVisible)
        {
            result -= 2;
        }

        if (!AssociatedObject.DayVisible)
        {
            result -= 2;
        }

        if (!AssociatedObject.YearVisible)
        {
            result -= 2;
        }

        return result;
    }

    private void MoveToNextEven(bool invertDirection)
    {
        var maxPosition = GetMaxPosition() + 1;
        var invertFactor = invertDirection ? -1 : 1;

        if (DatePickerPosition % 2 != 0)
        {
            DatePickerPosition -= 1;
        }

        DatePickerPosition = (DatePickerPosition + invertFactor * 2) % maxPosition;

        if (DatePickerPosition < 0)
        {
            DatePickerPosition = maxPosition + DatePickerPosition;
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
                if (!UpdateTempDateInput())
                {
                    return;
                }
                //UpdateCurrentPosition();
                MoveOneStep();
                break;
        }

        bool UpdateTempDateInput()
        {
            var _intInput = GetIntForVirtualKey(e.OriginalKey);

            if (_intInput is null)
            {
                return false;
            }

            if (TempDateInput is null)
            {
                TempDateInput = _intInput;
            }
            else
            {
                var newValue = (TempDateInput * 10) + _intInput;
                var currentPosition = GetCurrentDatePosition();

                switch (currentPosition)
                {
                    case CurrentDatePosition.Year:
                        if (newValue < 10000)
                        {
                            TempDateInput = newValue;
                        }
                        else
                        {
                            TempDateInput = _intInput;
                        }

                        if (AssociatedObject.SelectedDate is null)
                        {
                            AssociatedObject.SelectedDate = new DateTime(TempDateInput.Value, DateTime.Now.Month, DateTime.Now.Day);
                        }
                        else
                        {
                            AssociatedObject.SelectedDate = new DateTime(TempDateInput.Value, AssociatedObject.SelectedDate.Value.Month, AssociatedObject.SelectedDate.Value.Day);
                        }
                        break;

                   case CurrentDatePosition.Month:
                        if (newValue < 13)
                        {
                            TempDateInput = newValue;
                        }
                        else
                        {
                            TempDateInput = _intInput;
                        }

                        if (AssociatedObject.SelectedDate is null)
                        {
                            AssociatedObject.SelectedDate = new DateTime(DateTime.Now.Year, TempDateInput.Value, DateTime.Now.Day);
                        }
                        else
                        {
                            AssociatedObject.SelectedDate = new DateTime(AssociatedObject.SelectedDate.Value.Year, TempDateInput.Value, AssociatedObject.SelectedDate.Value.Day);
                        }
                        break;
                    default:
                        TempDateInput = null;
                        break;
                }
            }

            return true;
        }
    }

    private void UpdateCurrentPosition()
    {
        var currentPosition = GetCurrentDatePosition();
        switch (currentPosition)
        {
            case CurrentDatePosition.Year:
                if (TempDateInput < 10000)
                {
                    if (AssociatedObject.SelectedDate is null)
                    {
                        AssociatedObject.SelectedDate = new DateTime(TempDateInput.Value, DateTime.Now.Month, DateTime.Now.Day);
                    }
                    else
                    {
                        AssociatedObject.SelectedDate = new DateTime(TempDateInput.Value, AssociatedObject.SelectedDate.Value.Month, AssociatedObject.SelectedDate.Value.Day);
                    }
                }
                else
                {
                    goto default;
                }
                break;
            case CurrentDatePosition.Month:
                if (TempDateInput < 13)
                {
                    if (AssociatedObject.SelectedDate is null)
                    {
                        AssociatedObject.SelectedDate = new DateTime(DateTime.Now.Year, TempDateInput.Value, DateTime.Now.Day);
                    }
                    else
                    {
                        AssociatedObject.SelectedDate = new DateTime(AssociatedObject.SelectedDate.Value.Year, TempDateInput.Value, AssociatedObject.SelectedDate.Value.Day);
                    }
                }
                else
                {
                    goto default;
                }
                break;
            case CurrentDatePosition.Day:
                if (TempDateInput < 32)
                {
                    if (AssociatedObject.SelectedDate is null)
                    {
                        if (TempDateInput > DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month))
                        {
                            return;
                        }

                        AssociatedObject.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, TempDateInput.Value);
                    }
                    else
                    {
                        if (TempDateInput > DateTime.DaysInMonth(AssociatedObject.SelectedDate.Value.Year, AssociatedObject.SelectedDate.Value.Month))
                        {
                            return;
                        }

                        AssociatedObject.SelectedDate = new DateTime(AssociatedObject.SelectedDate.Value.Year, AssociatedObject.SelectedDate.Value.Month, TempDateInput.Value);
                    }
                }
                else
                {
                    goto default;
                }
                break;
            default:
                TempDateInput = null;
                break;
        }
    }

    private void MoveOneStep()
    {
        return;
       
        var maxPosition = GetMaxPosition() + 1;
        DatePickerPosition = (DatePickerPosition + 1) % maxPosition;

        if (DatePickerPosition % 2 == 0)
        {
            TempDateInput = null;
        }
    }

    private void AddToCurrentPosition(bool invert)
    {
        var currentPosition = GetCurrentDatePosition();
        var finalAdd = invert ? -1 : 1;

        switch (currentPosition)
        {
            case CurrentDatePosition.Year:
                AssociatedObject.SelectedDate = AssociatedObject.SelectedDate?.AddYears(finalAdd);
                break;
            case CurrentDatePosition.Month:
                AssociatedObject.SelectedDate = AssociatedObject.SelectedDate?.AddMonths(finalAdd);
                break;
            case CurrentDatePosition.Day:
                AssociatedObject.SelectedDate = AssociatedObject.SelectedDate?.AddDays(finalAdd);
                break;
            default:
                break;
        }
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
