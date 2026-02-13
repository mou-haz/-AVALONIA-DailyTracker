using DailyTracker.Base.Application.Navigation;

namespace DailyTracker.Styles;

public class NavigationItemTemplateSelector : FluentAvalonia.UI.Controls.DataTemplateSelector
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