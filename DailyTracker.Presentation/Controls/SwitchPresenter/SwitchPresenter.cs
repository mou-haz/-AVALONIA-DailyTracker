using Avalonia.Collections;
using Avalonia.Metadata;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DailyTracker.Controls;

public partial class Case : ObservableObject
{
    [ObservableProperty]
    private object content;

    [ObservableProperty]
    public bool isDefault;
   
    /*
    /// <summary>
    /// Gets or sets a value indicating whether this is the Active case to display when no values match the specified value in the <see cref="SwitchPresenter"/>. There should only be a single Active case provided. Do not set the <see cref="Value"/> property when setting <see cref="IsActive"/> to <c>true</c>. Active is <c>false</c>.
    /// </summary>
    public bool IsActive
    {
        get { return GetValue(IsActiveProperty); }
        set { SetValue(IsActiveProperty, value); }
    }
    /// <summary>
    /// Identifies the <see cref="IsActive"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsActiveProperty = AvaloniaProperty.Register<Case, bool>(nameof(IsActive));
    */

    /// <summary>
    /// Gets or sets the <see cref="Value"/> that this case represents. If it matches the <see cref="SwitchPresenter.Value"/> this case's <see cref="Content"/> will be displayed in the presenter.
    /// </summary>
    
    [ObservableProperty]
    private IList<object> values = [];
    
    internal bool Match(object value, Type? targetType)
    {
        return /*IsActive ||*/ Values?.Any(_val => CompareValues(value, _val, targetType)) ?? false;
    }
    
    private bool CompareValues(object? compare, object? value, Type? targetType)
    {
        if (compare == null || value == null)
        {
            return compare == value;
        }

        if (targetType is null ||
            (targetType == compare.GetType() &&
             targetType == value.GetType()))
        {
            // Default direct object comparison or we're all the proper type
            return compare.Equals(value);
        }

        if (compare.GetType() == targetType)
        {
            // If we have a TargetType and the first value is the right type
            // Then our 2nd value isn't, so convert to string and coerce.
            var valueBase2 = ConvertValue(targetType, value);

            return compare.Equals(valueBase2);
        }

        // Neither of our two values matches the type so
        // we'll convert both to a String and try and coerce it to the proper type.
        var compareBase = ConvertValue(targetType, compare);
        var valueBase = ConvertValue(targetType, value);

        return Equals(compareBase, valueBase);
    }

    /// <summary>
    /// Helper method to convert a value from a source type to a target type.
    /// </summary>
    /// <param name="targetType">The target type</param>
    /// <param name="value">The value to convert</param>
    /// <returns>The converted value</returns>
    private static object? ConvertValue(Type targetType, object? value)
    {
        if (targetType.IsInstanceOfType(value))
        {
            return value;
        }

        if (targetType.IsEnum && value is string str)
        {
            if (Enum.TryParse(targetType, str, out object? result))
            {
                return result!;
            }
            
            static object ThrowExceptionForKeyNotFound()
            {
                throw new InvalidOperationException("The requested enum value was not present in the provided type.");
            }

            return ThrowExceptionForKeyNotFound();
        }
        else
        {
            if (value is null)
            {
                return value;
            }
            
            return value.TryGetAsType(targetType, out var result) ? result : ThrowExceptionForFailedConversion(value, targetType);

            // return TypeConverterHelper.Convert(targetType, value);
           
           static object ThrowExceptionForFailedConversion(object? obj,Type targetType)
           {
               throw new InvalidOperationException($"Failed to convert object: {obj} of type: {obj?.GetType()} to type: {targetType.FullName}");
           }
        }
    }
}

/*
public partial class Case : AvaloniaObject
{
    /// <summary>
    /// Gets or sets the Content to display when this case is active.
    /// </summary>
    [Content]
    public object Content
    {
        get { return GetValue(ContentProperty); }
        set { SetValue(ContentProperty, value); }
    }

    /// <summary>
    /// Identifies the <see cref="Content"/> property.
    /// </summary>
    public static readonly StyledProperty<object> ContentProperty = AvaloniaProperty.Register<Case, object>(nameof(Content));

    /// <summary>
    /// Gets or sets a value indicating whether this is the default case to display when no values match the specified value in the <see cref="SwitchPresenter"/>. There should only be a single default case provided. Do not set the <see cref="Value"/> property when setting <see cref="IsDefault"/> to <c>true</c>. Default is <c>false</c>.
    /// </summary>
    public bool IsDefault
    {
        get { return GetValue(IsDefaultProperty); }
        set { SetValue(IsDefaultProperty, value); }
    }

    /// <summary>
    /// Identifies the <see cref="IsDefault"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDefaultProperty = AvaloniaProperty.Register<Case, bool>(nameof(IsDefault));

    /*
    /// <summary>
    /// Gets or sets a value indicating whether this is the Active case to display when no values match the specified value in the <see cref="SwitchPresenter"/>. There should only be a single Active case provided. Do not set the <see cref="Value"/> property when setting <see cref="IsActive"/> to <c>true</c>. Active is <c>false</c>.
    /// </summary>
    public bool IsActive
    {
        get { return GetValue(IsActiveProperty); }
        set { SetValue(IsActiveProperty, value); }
    }
    /// <summary>
    /// Identifies the <see cref="IsActive"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsActiveProperty = AvaloniaProperty.Register<Case, bool>(nameof(IsActive));
    #1#

    /// <summary>
    /// Gets or sets the <see cref="Value"/> that this case represents. If it matches the <see cref="SwitchPresenter.Value"/> this case's <see cref="Content"/> will be displayed in the presenter.
    /// </summary>
    public IList<object> Values
    {
        get { return GetValue(ValuesProperty); }
        set { SetValue(ValuesProperty, value); }
    }

    /// <summary>
    /// Identifies the <see cref="Value"/> property.
    /// </summary>
    public static readonly StyledProperty<IList<object>> ValuesProperty = AvaloniaProperty.Register<Case, IList<object>>(nameof(Values), []);

    internal bool Match(object value, Type? targetType)
    {
        return /*IsActive ||#1# Values?.Any(_val => CompareValues(value, _val, targetType)) ?? false;
    }
    
    private bool CompareValues(object? compare, object? value, Type? targetType)
    {
        if (compare == null || value == null)
        {
            return compare == value;
        }

        if (targetType is null ||
            (targetType == compare.GetType() &&
             targetType == value.GetType()))
        {
            // Default direct object comparison or we're all the proper type
            return compare.Equals(value);
        }

        if (compare.GetType() == targetType)
        {
            // If we have a TargetType and the first value is the right type
            // Then our 2nd value isn't, so convert to string and coerce.
            var valueBase2 = ConvertValue(targetType, value);

            return compare.Equals(valueBase2);
        }

        // Neither of our two values matches the type so
        // we'll convert both to a String and try and coerce it to the proper type.
        var compareBase = ConvertValue(targetType, compare);
        var valueBase = ConvertValue(targetType, value);

        return Equals(compareBase, valueBase);
    }

    /// <summary>
    /// Helper method to convert a value from a source type to a target type.
    /// </summary>
    /// <param name="targetType">The target type</param>
    /// <param name="value">The value to convert</param>
    /// <returns>The converted value</returns>
    private static object? ConvertValue(Type targetType, object? value)
    {
        if (targetType.IsInstanceOfType(value))
        {
            return value;
        }

        if (targetType.IsEnum && value is string str)
        {
            if (Enum.TryParse(targetType, str, out object? result))
            {
                return result!;
            }
            
            static object ThrowExceptionForKeyNotFound()
            {
                throw new InvalidOperationException("The requested enum value was not present in the provided type.");
            }

            return ThrowExceptionForKeyNotFound();
        }
        else
        {
            if (value is null)
            {
                return value;
            }
            
            return value.TryGetAsType(targetType, out var result) ? result : ThrowExceptionForFailedConversion(value, targetType);

            // return TypeConverterHelper.Convert(targetType, value);
           
           static object ThrowExceptionForFailedConversion(object? obj,Type targetType)
           {
               throw new InvalidOperationException($"Failed to convert object: {obj} of type: {obj?.GetType()} to type: {targetType.FullName}");
           }
        }
    }
}
*/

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
    public static readonly StyledProperty<Case> CurrentCaseProperty = AvaloniaProperty.Register<SwitchPresenter, Case>(nameof(CurrentCase));
    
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
    public static readonly StyledProperty<CaseCollection> SwitchCasesProperty = AvaloniaProperty.Register<SwitchPresenter, CaseCollection>(nameof(SwitchCases));
    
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
    public static readonly StyledProperty<object> ValueProperty = AvaloniaProperty.Register<SwitchPresenter, object>(nameof(Value));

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
    public static readonly StyledProperty<Type?> TargetTypeProperty = AvaloniaProperty.Register<SwitchPresenter, Type?>(nameof(TargetType));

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

/// <summary>
/// An collection of <see cref="Case"/> to help with XAML interop.
/// </summary>
public class CaseCollection : AvaloniaList<Case>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CaseCollection"/> class.
    /// </summary>
    public CaseCollection()
    {
    }
}