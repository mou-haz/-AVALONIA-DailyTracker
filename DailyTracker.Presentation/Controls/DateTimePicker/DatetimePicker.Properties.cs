using System.Text.RegularExpressions;

namespace DailyTracker.Controls;

public sealed partial class DateTimePicker
{
    private const string DefaultDisplayFormat = "yyyy - MMM - dd, ddd, hh:mm tt";

    #region AllowNullInput

    public bool AllowNullInput
    {
        get => GetValue(AllowNullInputProperty);
        set => SetValue(AllowNullInputProperty, value);
    }

    public static readonly StyledProperty<bool> AllowNullInputProperty =
        AvaloniaProperty.Register<DateTimePicker, bool>(nameof(AllowNullInput), false);

    #endregion

    #region EmptyPlaceholder

    public string EmptyPlaceholder
    {
        get => GetValue(EmptyPlaceholderProperty);
        set => SetValue(EmptyPlaceholderProperty, value);
    }

    public static readonly StyledProperty<string> EmptyPlaceholderProperty =
        AvaloniaProperty.Register<DateTimePicker, string>(nameof(EmptyPlaceholder), string.Empty);

    #endregion

    #region Header

    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly StyledProperty<object> HeaderProperty =
        AvaloniaProperty.Register<DateTimePicker, object>(nameof(Header));

    #endregion

    #region DisplayFormat

    public string DisplayFormat
    {
        get => GetValue(DisplayFormatProperty);
        set => SetValue(DisplayFormatProperty, value);
    }

    private void OnDisplayFormatChanged(string newValue)
    {
        UpdateAdjustedDisplayFormat(SelectedValue);
        UpdateEditFormat(newValue);
    }

    public static readonly StyledProperty<string> DisplayFormatProperty =
        AvaloniaProperty.Register<DateTimePicker, string>(nameof(DisplayFormat), DefaultDisplayFormat);

    #endregion

    #region SelectedValue

    public DateTime? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    public static readonly StyledProperty<DateTime?> SelectedValueProperty =
        AvaloniaProperty.Register<DateTimePicker, DateTime?>(nameof(SelectedValue),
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
        if (textbox is null)
        {
            return;
        }

        textbox.Text = newValue switch
        {
            null => string.Empty,
            DateTime newSelected => newSelected.ToString(DisplayFormat),
            _ => textbox.Text
        };
    }

    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DisplayFormatProperty)
        {
            OnDisplayFormatChanged(change.NewValue as string);
        }
        else if (change.Property == SelectedValueProperty)
        {
            OnSelectedValueChanged(change.NewValue);
        }
    }

    private string AdjustedDisplayFormat { get; set; }

    private void UpdateAdjustedDisplayFormat(DateTime? selectedValue)
    {
        AdjustedDisplayFormat = GetAdjustedDisplayFormat(DisplayFormat, selectedValue);
    }

    private string GetAdjustedDisplayFormat(string originFormat, DateTime? selectedValue) => selectedValue is null
        ? originFormat
        : originFormat switch
        {
            "g" => "MM/dd/yyyy HH:mm",
            "G" => "MM/dd/yyyy HH:mm:ss",
            _ => VariableDatePartsRegex()
                .Replace(originFormat, match =>
                {
                    var before = match.Groups["before"].Value;
                    var after = match.Groups["after"].Value;

                    var toReplaceWithPart = match.Groups["result"].Value switch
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

    private const char alternativeMonthChar = 'ش';
    private const char alternativeDayChar = 'ي';
    private const char alternativeAmPmChar = 'ل';

    private const string shortMonthFormat = "MMM";
    private const string longMonthFormat = "MMMM";
    private const string shortDayFormat = "ddd";
    private const string longDayFormat = "dddd";
    private const string meridianFormat = "tt";

    [GeneratedRegex(
        @$"(?<before>(^|[^M])(?<!M))(?<result>{shortMonthFormat})(?<after>([^M]|$))|(?<before>(^|[^M])(?<!M))(?<result>{longMonthFormat})(?<after>([^M]|$))|(?<before>(^|[^d])(?<!d))(?<result>{shortDayFormat})(?<after>([^d]|$))|(?<before>(^|[^d])(?<!d))(?<result>{longDayFormat})(?<after>([^d]|$))|(?<before>(^|[^t])(?<!t))(?<result>{meridianFormat})(?<after>([^t]|$))",
        RegexOptions.Compiled)]
    private static partial Regex VariableDatePartsRegex();
}