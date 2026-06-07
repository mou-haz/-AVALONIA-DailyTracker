using DailyTracker.Base.Application.Navigation;
using FluentAvalonia.UI.Controls;

namespace DailyTracker.Styles;

public class NavigationItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate NavigationItemTemplate { get; set; }
    public DataTemplate NavigationItemSeparatorTemplate { get; set; }
    public DataTemplate NavigationItemWithBadgeTemplate { get; set; }

    protected override IDataTemplate SelectTemplateCore(object item) => item switch
    {
        IBareNavigationItem { NavigationItemType: NavigationItemType.Separator } =>
            NavigationItemSeparatorTemplate,
        INavigationItemWithBadge => NavigationItemWithBadgeTemplate,
        INavigationItem => NavigationItemTemplate,
        _ => base.SelectTemplateCore(item)
    };
}