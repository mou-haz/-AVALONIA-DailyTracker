using DateTime = System.DateTime;

namespace DailyTracker.Controls;

public sealed partial class DateTimePicker : TemplatedControl
{
    ~DateTimePicker()
    {
        listener?.Dispose();
    }

    private const string PART_TextBox = "PART_TextBox";
    private TextBox textbox;

    /// <summary>
    /// flag for text change;
    /// </summary>
    private bool textChanged;

    /// <summary>
    /// flag for continous change, so timer update will skip validation if user is still making changes, otherwise,
    /// if user stopped changes, flag won't be set and timer will set it to false in one tick, and validate input in next tick
    /// so, it updates after > <see cref="TEXTBOX_UpdateInterval_InMilliseconds"/>
    /// </summary>
    private bool shouldSkip;

    private IDisposable? listener;
    private bool ignoreSelectionChange;
    
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        textbox = e.NameScope.Find<TextBox>(PART_TextBox);

        CheckTextboxText();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        if (textbox is null)
        {
            return;
        }
        
        textbox.TextChanged += OnTextChanged;

        textbox.GotFocus += HandleTextboxFocus;
        textbox.LostFocus += HandleTextboxLosingFocus;

        listener = textbox.GetPropertyChangedObservable(TextBox.SelectionStartProperty)
            .Subscribe(_ =>
            {
                if (ignoreSelectionChange)
                {
                    return;
                }

                ignoreSelectionChange = true;
                HandleSelectionChanging(textbox.SelectionStart, textbox.SelectionEnd);
            });
        
        textbox.KeyUp += KeydownWeakListener.OnEvent; 
        
        textbox.PointerReleased += HandlePointerPressed;
        textbox.PointerWheelChanged += WeakWheelListener.OnEvent;

        textbox.DoubleTapped += HandleDoubleTap;
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        textChanged = true;
        shouldSkip = true;
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        base.OnUnloaded(e);
       
        if (textbox is null)
        {
            return;
        }

        textbox.TextChanged -= OnTextChanged;

        textbox.GotFocus -= HandleTextboxFocus;
        textbox.LostFocus -= HandleTextboxLosingFocus;

        listener?.Dispose();
        textbox.KeyUp -= KeydownWeakListener.OnEvent; 

        textbox.PointerReleased -= HandlePointerPressed;
        textbox.PointerWheelChanged -= WeakWheelListener.OnEvent;

        textbox.DoubleTapped -= HandleDoubleTap;
    }

    private void CheckTextboxText()
    {
        if (SelectedValue is not null || AllowNullInput)
        {
            textbox.Text = SelectedValue?.ToString(DisplayFormat);
            return;
        }

        SelectedValue = DateTime.Now;
    }

    [RelayCommand]
    private void SelectNow()
    {
        SelectedValue = DateTime.Now;
    }

    [RelayCommand]
    private void OnConfirmSelection(DateTime newValue)
    {
        SelectedValue = newValue;
    }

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

    public static FuncMultiValueConverter<object, DateTime> GetDatetimeFromPartsConverter =
        new(parametersEnumerable =>
        {
            var parameters = parametersEnumerable.AsArray();
            if (parameters.Length < 2 || parameters[0] is not DateTime selectedDate ||
                parameters[1] is not TimeSpan selectedTime)
            {
                return DateTime.Now;
            }

            return new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, selectedTime.Hours,
                selectedTime.Minutes, selectedTime.Seconds);
        });
}