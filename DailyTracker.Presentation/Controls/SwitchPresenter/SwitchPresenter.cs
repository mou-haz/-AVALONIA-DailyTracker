namespace DailyTracker.Controls;

public sealed partial class SwitchPresenter : ContentControl
{
    /// <summary>
    /// Gets the current <see cref="Case"/> which is being displayed.
    /// </summary>
    public Case? CurrentCase
    {
        get { return GetValue(CurrentCaseProperty); }
        private set { SetValue(CurrentCaseProperty, value); }
    }

    /// <summary>
    /// Identifies the <see cref="CurrentCase"/> property.
    /// </summary>
    public static readonly StyledProperty<Case> CurrentCaseProperty =
        AvaloniaProperty.Register<SwitchPresenter, Case>(nameof(CurrentCase));

    /// <summary>
    /// Gets or sets a value representing the collection of cases to evaluate.
    /// </summary>
    public CaseCollection SwitchCases
    {
        get { return GetValue(SwitchCasesProperty); }
        set { SetValue(SwitchCasesProperty, value); }
    }

    /// <summary>
    /// Identifies the <see cref="SwitchCases"/> property.
    /// </summary>
    public static readonly StyledProperty<CaseCollection> SwitchCasesProperty =
        AvaloniaProperty.Register<SwitchPresenter, CaseCollection>(nameof(SwitchCases));

    /// <summary>
    /// Gets or sets a value indicating the value to compare all cases against. When this value is bound to and changes, the presenter will automatically evaluate cases and select the new appropriate content from the switch.
    /// </summary>
    public object Value
    {
        get { return GetValue(ValueProperty); }
        set { SetValue(ValueProperty, value); }
    }

    /// <summary>
    /// Identifies the <see cref="Value"/> property.
    /// </summary>
    public static readonly StyledProperty<object> ValueProperty =
        AvaloniaProperty.Register<SwitchPresenter, object>(nameof(Value));

    /// <summary>
    /// Gets or sets a value indicating which type to first cast and compare provided values against.
    /// </summary>
    public Type? TargetType
    {
        get { return GetValue(TargetTypeProperty); }
        set { SetValue(TargetTypeProperty, value); }
    }

    /// <summary>
    /// Identifies the <see cref="TargetType"/> property.
    /// </summary>
    public static readonly StyledProperty<Type?> TargetTypeProperty =
        AvaloniaProperty.Register<SwitchPresenter, Type?>(nameof(TargetType));

    private void OnValuePropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        EvaluateCases();
    }

    private void OnSwitchCasesPropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        EvaluateCases();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwitchPresenter"/> class.
    /// </summary>
    public SwitchPresenter()
    {
        this.GetPropertyChangedObservable(SwitchCasesProperty).Subscribe(OnSwitchCasesPropertyChanged);
        this.GetPropertyChangedObservable(ValueProperty).Subscribe(OnValuePropertyChanged);

        SwitchCases = [];
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        EvaluateCases();
    }

    private void EvaluateCases()
    {
        if (SwitchCases.Count == 0)
        {
            // If we have no cases, then we can't match anything.
            if (CurrentCase is null)
            {
                return;
            }

            // Only bother clearing our actual content if we had something before.
            Content = null;
            CurrentCase = null;

            return;
        }

        var currentValue = Value;
        var targetType = TargetType;

        if (CurrentCase?.Match(currentValue, targetType) == true)
        {
            // If the current case we're on already matches our current value,
            // then we don't have any work to do.
            return;
        }

        Case? xdefault = null;
        Case? newcase = null;

        foreach (Case xcase in SwitchCases)
        {
            if (xcase.IsDefault)
            {
                // If there are multiple default cases provided, this will override and just grab the last one, the developer will have to fix this in their XAML. We call this out in the case comments.
                xdefault = xcase;
                continue;
            }

            if (!xcase.Match(currentValue, targetType))
            {
                continue;
            }

            newcase = xcase;
            break;
        }

        if (newcase == null && xdefault != null)
        {
            // Inject default if we found one without matching anything
            newcase = xdefault;
        }

        // Only bother changing things around if we actually have a new case.
        if (newcase == CurrentCase)
        {
            return;
        }

        // If we don't have any cases or default, setting these to null is what we want to be blank again.
        Content = newcase?.Content;
        CurrentCase = newcase;
    }
}