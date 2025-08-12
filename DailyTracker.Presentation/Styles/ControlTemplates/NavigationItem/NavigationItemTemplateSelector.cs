using DailyTracker.Base.Application.Navigation;

namespace DailyTracker.Styles;

public class NavigationItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate NavigationItemTemplate { get; set; }
    public DataTemplate NavigationItemSeparatorTemplate { get; set; }

    protected override IDataTemplate SelectTemplateCore(object item) => item is not IBareNavigationItem navigationItem
        ? base.SelectTemplateCore(item)
        : navigationItem.NavigationItemType switch
        {
            NavigationItemType.NavigationItem => NavigationItemTemplate,
            NavigationItemType.Separator => NavigationItemSeparatorTemplate,
            _ => NavigationItemSeparatorTemplate
        };
}