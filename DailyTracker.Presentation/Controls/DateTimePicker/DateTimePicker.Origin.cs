/*using System.Text.RegularExpressions;
using DailyTracker.Application.Common.Services.TimeConverterService;

namespace DailyTracker.Controls;

public sealed partial class DateTimePicker : TemplatedControl
{
    private const int TEXTBOX_UpdateInterval_InMilliseconds = 250;
    private const string PART_TextBox = "PART_TextBox";
    private TextBox textbox;
    private DispatcherTimer textboxUpdateTimer;

    private bool textChanged;
    private bool shouldSkip;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        textbox = e.NameScope.Find<TextBox>(PART_TextBox)!;

        CheckTextboxText();

        textbox.TextChanged += (sender, args) =>
        {
            textChanged = true;
            shouldSkip = true;
        };

        textbox.GotFocus += (sender, args) =>
        {
            textboxUpdateTimer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromMilliseconds(TEXTBOX_UpdateInterval_InMilliseconds)
            };

            textboxUpdateTimer.Tick += (sender, args) =>
            {
                if (!textChanged)
                {
                    return;
                }

                if (shouldSkip)
                {
                    shouldSkip = false;
                    return;
                }

                var _ = TryExtratDatetimeFromTextbox(out var result, out var extractedFormat);
                textChanged = false;
            };

            textboxUpdateTimer.Start();
        };

        textbox.LostFocus += (sender, args) =>
        {
            var _textbox = (TextBox)sender;
            textboxUpdateTimer.Stop();
            textboxUpdateTimer = null;

            if (string.IsNullOrWhiteSpace(_textbox.Text))
            {
                SelectedValue = null;
            }
            else if (TryExtratDatetimeFromTextbox(out var result, out var _) && SelectedValue != result)
            {
                SelectedValue = result;
            }
        };

        keydownWeakListener ??= new(textbox)
        {
            OnEventAction = (instance, sender, args) =>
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

                            if (SelectedValue is null)
                            {
                                SelectedValue = DateTime.Now;
                                //adjustedDisplayFormat will be readjusted after updating value
                                var adjustedDisplayFormat = AdjustedDisplayFormat;
                                (instance.SelectionStart, var length) = GetNewSelectRange(-1, adjustedDisplayFormat);
                                instance.SelectionEnd = instance.SelectionStart + length;
                            }
                            else
                            {
                                var currentSelectedIndex = instance.SelectionStart;
                                var adjustedDisplayFormat = AdjustedDisplayFormat;
                                (instance.SelectionStart,  var length) = GetNewSelectRange(currentSelectedIndex, adjustedDisplayFormat);
                                instance.SelectionEnd = instance.SelectionStart + length;
                            }

                            args.Handled = true;
                            break;

                        case Key.Left:
                            int newIndex;
                            int newLength;

                            if (SelectedValue is null)
                            {
                                SelectedValue = DateTime.Now;
                                //adjustedDisplayFormat will be readjusted after updating value
                                var adjustedDisplayFormatReverse = string.Concat(AdjustedDisplayFormat.Reverse());
                                (newIndex, newLength) = GetNewSelectRange(-1, adjustedDisplayFormatReverse);
                            }
                            else
                            {
                                var currentSelectedIndexReverse = instance.Text.Length - instance.SelectionStart - 1;
                                var adjustedDisplayFormatReverse = string.Concat(AdjustedDisplayFormat.Reverse());
                                (newIndex, newLength) = GetNewSelectRange(currentSelectedIndexReverse, adjustedDisplayFormatReverse);
                            }

                            instance.SelectionStart = instance.Text.Length - newIndex - newLength;
                            instance.SelectionEnd = instance.Text.Length - newIndex;

                            args.Handled = true;
                            break;
                    }

                    static (int, int) GetNewSelectRange(int currentSelectedIndex, string adjustedDisplayFormat)
                    {
                        if (string.IsNullOrWhiteSpace(adjustedDisplayFormat))
                        {
                            return (0, 0);
                        }

                        if (currentSelectedIndex < 0 || currentSelectedIndex > adjustedDisplayFormat.Length - 1)
                        {
                            return (0, FindSequenceEnd(adjustedDisplayFormat, 0) + 1);
                        }

                        var nextIndexAfterPart = FindFirstDifferentAfterIndex(adjustedDisplayFormat, currentSelectedIndex, ShouldIgnoreFunc(adjustedDisplayFormat, currentSelectedIndex));
                        nextIndexAfterPart = nextIndexAfterPart < 0 ? 0 : FindBeggining(adjustedDisplayFormat, nextIndexAfterPart);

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
                                return (source[toTestIndex] == target && (toTestIndex == 0 || source[toTestIndex - 1] == target)) ||
                                                        !char.IsLetter(source[toTestIndex]);
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DatetimePicker] keydownWeakListener ERROR: {ex.GetExceptionDescription()}");
                }
            }
        };

        textbox.KeyUp += keydownWeakListener.OnEvent;
    }
    
    private void CheckTextboxText()
    {
        if (SelectedValue is null)
        {
            if (AllowNullInput)
            {
                return;
            }

            SelectedValue = DateTime.Now;
        }

        textbox.Text = SelectedValue.Value.ToString(DisplayFormat);
    }

    private bool TryExtratDatetimeFromTextbox(out DateTime? result, out string format)
    {
        var displayFormat = DisplayFormat;
        format = displayFormat;
        var sourceString = textbox.Text;
        if (DateTime.TryParseExact(sourceString, displayFormat, CultureInfo.CurrentCulture, DateTimeStyles.None, out var _result))
        {
            result = _result;
            return true;
        }

        if (DateTime.TryParse(sourceString, out _result))
        {
            result = _result;
            var tempSelectionIndex = textbox.SelectionStart;
            var tempSelectionLength = textbox.SelectionEnd;

            textbox.Text = result.Value.ToString(displayFormat);

            textbox.SelectionStart = tempSelectionIndex;
            textbox.SelectionEnd = tempSelectionLength;
            return true;
        }

        if (AllowNullInput && string.IsNullOrWhiteSpace(sourceString))
        {
            result = null;
            return true;
        }
        
        result = SelectedValue;
        textbox.Text = SelectedValue?.ToString(displayFormat);
        return false;
    }

    private void UpdateSelectedValue(TextBox instance, int toAdd)
    {
        var selectedIndex = instance.SelectionStart;
        var newValue = TryExtratDatetimeFromTextbox(out var result, out var resultFormat) && result is not null ? result.Value : SelectedValue ?? DateTime.Now;

        var adjustedDisplayFormat = GetAdjustedDisplayFormat(resultFormat, newValue);

        var datetimeCharInFormat = adjustedDisplayFormat[selectedIndex];

        DateTimePart? selectedPart = datetimeCharInFormat switch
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
            DateTimePart.AmPm => newValue.Hour < 12 ? newValue.AddHours(toAdd * 12) : newValue.AddHours(toAdd * -12),
            _ => throw new NotImplementedException("[DatetimePicker] selected picker index not handled")
        };

        SelectedValue = newValue;
        var afterFormat = AdjustedDisplayFormat;

        var newStart = FindBeggining(afterFormat, FindClosestIndex(afterFormat, datetimeCharInFormat, selectedIndex));
        instance.SelectionStart = newStart;
        instance.SelectionEnd = FindSequenceEnd(afterFormat, newStart) + 1;
    }

    private static int FindClosestIndex(string source, char toLookFor, int reference)
    {
        var firstIndex = source.Length > reference ? reference : source.IndexOf(toLookFor);
        while (true)
        {
            var currentIndex = source.IndexOf(toLookFor, firstIndex + 1);

            if (currentIndex < 0)
            {
                return firstIndex;
            }

            if (Math.Abs(currentIndex - reference) > Math.Abs(firstIndex - reference))
            {
                return firstIndex;
            }
        }
    }

    private static int FindBeggining(string source, int index)
    {
        if (index < 0 || index >= source.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "[DatetimePicker] FindBeggining: Index is out of range.");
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
            throw new ArgumentOutOfRangeException(nameof(index), "[DatetimePicker] FindSequenceEnd: Index is out of range.");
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
            throw new ArgumentOutOfRangeException(nameof(index), "[DatetimePicker] FindSequenceEnd: Index is out of range.");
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

    private string AdjustedDisplayFormat { get; set; }

    private void UpdateAdjustedDisplayFormat(DateTime? selectedValue)
    {
        AdjustedDisplayFormat = GetAdjustedDisplayFormat(DisplayFormat, selectedValue);
    }

    private string GetAdjustedDisplayFormat(string originFormat, DateTime? selectedValue)
    {
        if (selectedValue is null)
        {
            return originFormat;
        }

        if (string.IsNullOrWhiteSpace(originFormat))
        {
            return originFormat;
        }

        var adjustedDisplayFormat = originFormat;

        adjustedDisplayFormat = adjustedDisplayFormat switch
        {
            "g" => "MM/dd/yyyy HH:mm",
            "G" => "MM/dd/yyyy HH:mm:ss",
            _ => VariableDatePartsRegex()
                .Replace(adjustedDisplayFormat, match =>
                {
                    var before = match.Groups["before"].Value;
                    var after = match.Groups["after"].Value;

                    var toReplaceWithPart =match.Groups["result"].Value switch
                    {
                        longMonthFormat => string.Concat(Enumerable.Repeat(alternativeMonthChar,
                            CultureInfo.CurrentCulture.DateTimeFormat.MonthNames[selectedValue.Value.Month - 1]
                                .Length)),

                        shortMonthFormat => string.Concat(Enumerable.Repeat(alternativeMonthChar,
                            CultureInfo.CurrentCulture.DateTimeFormat
                                .AbbreviatedMonthNames[selectedValue.Value.Month - 1]
                                .Length)),

                        longDayFormat => string.Concat(Enumerable.Repeat(alternativeDayChar,
                            CultureInfo.CurrentCulture.DateTimeFormat.DayNames[(int)selectedValue.Value.DayOfWeek]
                                .Length)),

                        shortDayFormat => string.Concat(Enumerable.Repeat(alternativeDayChar,
                            CultureInfo.CurrentCulture.DateTimeFormat
                                .AbbreviatedDayNames[(int)selectedValue.Value.DayOfWeek].Length)),

                        meridianFormat => string.Concat(Enumerable.Repeat(alternativeAmPmChar,
                            selectedValue.Value.Hour < 12
                                ? CultureInfo.CurrentCulture.DateTimeFormat.AMDesignator.Length
                                : CultureInfo.CurrentCulture.DateTimeFormat.PMDesignator.Length)),

                        _ => string.Empty
                    };

                    return before + toReplaceWithPart + after;
                })
        };

        return adjustedDisplayFormat;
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

    private void CheckDefaultValue()
    {
        if (!AllowNullInput && SelectedValue is null)
        {
            SelectedValue = DateTime.Now;
        }
    }

    private WeakEventListener<TextBox, object, KeyEventArgs>? keydownWeakListener;

    #region AllowNullInput
    public bool AllowNullInput
    {
        get => GetValue(AllowNullInputProperty);
        set => SetValue(AllowNullInputProperty, value);
    }

    public static readonly StyledProperty<bool> AllowNullInputProperty = AvaloniaProperty.Register<DateTimePicker, bool>(nameof(AllowNullInput), false);
    #endregion

    #region EmptyPlaceholder
    public string EmptyPlaceholder
    {
        get => GetValue(EmptyPlaceholderProperty);
        set => SetValue(EmptyPlaceholderProperty, value);
    }

    public static readonly StyledProperty<string> EmptyPlaceholderProperty = AvaloniaProperty.Register<DateTimePicker, string>(nameof(EmptyPlaceholder), string.Empty);
    #endregion

    #region Header
    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly StyledProperty<object> HeaderProperty = AvaloniaProperty.Register<DateTimePicker, object>(nameof(Header));
    #endregion

    #region DisplayFormat
    public string DisplayFormat
    {
        get => GetValue(DisplayFormatProperty);
        set => SetValue(DisplayFormatProperty, value);
    }

    private void OnDisplayFormatChanged() => UpdateAdjustedDisplayFormat(SelectedValue);
    public static readonly StyledProperty<string> DisplayFormatProperty = AvaloniaProperty.Register<DateTimePicker, string>(nameof(DisplayFormat), "yyyy - MMM - dd, ddd, hh:mm tt");
    #endregion

    #region SelectedValue
    public DateTime? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    public static readonly StyledProperty<DateTime?> SelectedValueProperty = AvaloniaProperty.Register<DateTimePicker, DateTime?>(nameof(SelectedValue),
        coerce: (obj, newValue) =>
        {
            if (obj is not DateTimePicker picker)
            {
                return newValue;
            }

            if (newValue is null && !picker.AllowNullInput)
            {
                return picker.SelectedValue;
            }

            picker.UpdateAdjustedDisplayFormat(newValue);
            return newValue;
        });

    private void OnSelectedValueChanged(object? newValue)
    {
        if (textbox is null || newValue is not DateTime newSelected)
        {
            return;
        }

        textbox.Text = newSelected.ToString(DisplayFormat);
    }

    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DisplayFormatProperty)
        {
            OnDisplayFormatChanged();
        }
        else if (change.Property == SelectedValueProperty)
        {
            OnSelectedValueChanged(change.NewValue);
        }
    }

    [RelayCommand]
    private void SelectNow()
    {
        SelectedValue = DateTime.Now;
    }

    [RelayCommand]
    private void SelectNull()
    {
        SelectedValue = null;
    }

    private const char alternativeMonthChar = 'ش';
    private const char alternativeDayChar = 'ي';
    private const char alternativeAmPmChar = 'ل';

    private const string shortMonthFormat = "MMM";
    private const string longMonthFormat = "MMMM";
    private const string shortDayFormat = "ddd";
    private const string longDayFormat = "dddd";
    private const string meridianFormat = "tt";

    [GeneratedRegex(@$"(?<before>(^|[^M])(?<!M))(?<result>{shortMonthFormat})(?<after>([^M]|$))|(?<before>(^|[^M])(?<!M))(?<result>{longMonthFormat})(?<after>([^M]|$))|(?<before>(^|[^d])(?<!d))(?<result>{shortDayFormat})(?<after>([^d]|$))|(?<before>(^|[^d])(?<!d))(?<result>{longDayFormat})(?<after>([^d]|$))|(?<before>(^|[^t])(?<!t))(?<result>{meridianFormat})(?<after>([^t]|$))", RegexOptions.Compiled)]
    private static partial Regex VariableDatePartsRegex();
    
    public static FuncMultiValueConverter<object, bool> ShouldDeleteButtonBeVisibleConverter =
        new(parametersEnumerable =>
        {
            var parameters = parametersEnumerable.AsArray();
            if (parameters.Length < 3 || parameters[0] is not bool allowNull || parameters[1] is not bool isFocused ||
                parameters[2] is not string currentText)
            {
                return false;
            }

            return allowNull && isFocused && !string.IsNullOrWhiteSpace(currentText);
        });
}*/