using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Base.Application.UtilityRecords.Navigation;

namespace DailyTracker.Styles;
public class NavigationItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate NavigationItemTemplate { get; set; }
    public DataTemplate NavigationItemSeparatorTemplate { get; set; }

    protected override IDataTemplate SelectTemplateCore(object item)
    {
        if (item is not NavigationItem navigationItem)
        {
            return base.SelectTemplateCore(item);
        }

        return navigationItem.NavigationItemType switch
        {
            NavigationItemType.NavigationItem => NavigationItemTemplate,
            NavigationItemType.Separator => NavigationItemSeparatorTemplate,
            _ => NavigationItemSeparatorTemplate
        };
    }
}