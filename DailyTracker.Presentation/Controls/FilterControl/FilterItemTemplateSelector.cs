using DailyTracker.Base.Application.Filtering.FilterCriteriaItems;

namespace DailyTracker.Controls;

public class FilterItemTemplateSelector : IDataTemplate
{
    public IDataTemplate? GroupTemplate { get; set; }
    public IDataTemplate? ItemTemplate { get; set; }

    public Control? Build(object? param) => (param switch
    {
        FilterCriteriaGroup => GroupTemplate,
        FilterCriteriaItem => ItemTemplate,
        _ => null
    })?.Build(param);

    public bool Match(object? data) => data is IFilterCriteriaNode;
}