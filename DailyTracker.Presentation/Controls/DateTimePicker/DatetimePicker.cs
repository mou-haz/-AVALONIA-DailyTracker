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

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        textbox = e.NameScope.Find<TextBox>(PART_TextBox);
        
        CheckTextboxText();

        textbox.TextChanged += (sender, args) =>
        {
            textChanged = true;
            shouldSkip = true;
        };

        //textbox.SelectionChanging += HandleSelectionChanging;
        listener = textbox.GetPropertyChangedObservable(TextBox.SelectionStartProperty).Subscribe(
            eventArgs =>
            {
                if (eventArgs.NewValue is not int _newStart || eventArgs.Sender is not TextBox _textBox)
                {
                    return;
                }

                var length = Math.Max(_textBox.SelectionEnd - _newStart, 0);
                HandleSelectionChanging(_newStart, length);
            });
        
        textbox.GotFocus += HandleTextboxFocus;

        textbox.LostFocus += HandleTextboxLosingFocus;

        textbox.KeyUp += KeydownWeakListener.OnEvent;
    }

    private void CheckTextboxText()
    {
        if (SelectedValue is not null || AllowNullInput)
        {
            return;
        }

        SelectedValue = DateTime.Now;
    }

    [RelayCommand]
    private void SelectNow()
    {
        SelectedValue = DateTime.Now;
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
}