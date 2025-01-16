using CommunityToolkit.Mvvm.ComponentModel;

namespace DailyTracker.Controls;

public partial class Case : ObservableObject
{
    [ObservableProperty]
    private object content;

    [ObservableProperty]
    public bool isDefault;
    
    /// <summary>
    /// Gets or sets the <see cref="Value"/> that this case represents. If it matches the <see cref="SwitchPresenter.Value"/> this case's <see cref="Content"/> will be displayed in the presenter.
    /// </summary>
    
    [ObservableProperty]
    private IList<object> values = [];
    
    internal bool Match(object value, Type? targetType)
    {
        return Values?.Any(_val => CompareValues(value, _val, targetType)) ?? false;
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