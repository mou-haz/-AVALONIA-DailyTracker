using Ardalis.SmartEnum;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Base.Application.Utilities.DomainEntityFilter.SpecificPropertyFilters;

namespace DailyTracker.Controls;

public sealed class FilterInputSectionParameterControlTemplateSelector : IDataTemplate
{
    public DataTemplate? NumericDataTemplate { get; set; }
    public DataTemplate? DatetimeDataTemplate { get; set; }
    public DataTemplate? ClosedEnumerationDataTemplate { get; set; }

    public DataTemplate? PropertiesSuggestionDataTemplate { get; set; }
    public DataTemplate? TextDataTemplate { get; set; }
    public DataTemplate? EmptyDataTemplate { get; set; }

    public Control? Build(object? param) => (param switch
    {
        DoubleFilter or DecimalFilter or IntFilter => NumericDataTemplate,
        StringFilter => TextDataTemplate,
        DatetimeFilter => DatetimeDataTemplate,
        CompareToSelfPropertyFilter => PropertiesSuggestionDataTemplate,
        { } => ClosedEnumerationDataTemplate,
        _ => EmptyDataTemplate,
    })?.Build(param);

    public bool Match(object? data) => data is BaseFilter;
}