using Ardalis.SmartEnum;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Base.Domain.Common.Extensions;

namespace DailyTracker.Controls;
public sealed class FilterInputSectionParameterControlTemplateSelector : IDataTemplate
{
    public DataTemplate? NumericDataTemplate { get; set; }
    public DataTemplate? DatetimeDataTemplate { get; set; }
    public DataTemplate? ClosedEnumerationDataTemplate { get; set; }
    public DataTemplate? TextDataTemplate { get; set; }
    public DataTemplate? EmptyDataTemplate { get; set; }

    public Control? Build(object? param)
    {
        if (param is not Type targetedType)
        {
            return EmptyDataTemplate?.Build(null);
        }

        return targetedType switch
        {
            _ when targetedType.IsNumericType() => NumericDataTemplate?.Build(param),

            _ when targetedType.IsTypeOrNullableType<string>() => TextDataTemplate?.Build(param),

            _ when targetedType.IsTypeOrNullableType<DateTime>() => DatetimeDataTemplate?.Build(param),

            _ when IsClosedEnumeration(targetedType) => ClosedEnumerationDataTemplate?.Build(param),

            _ => EmptyDataTemplate?.Build(param)
        };

        bool IsClosedEnumeration(Type? type)
        {
            if (type is null)
            {
                return false;
            }

            var underlyingType = Nullable.GetUnderlyingType(type);
            return (underlyingType is not null &&
                (underlyingType.IsEnum || underlyingType.IsSmartEnum())) ||
                type.IsEnum || type.IsSmartEnum();
        }
    }

    public bool Match(object? data) => data is Type;
}