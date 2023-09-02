using FluentAvalonia.UI.Controls;

namespace DailyTracker.Presentation.Extensions;

// From Winui TemplateStudio
// Extension class to set the navigation target for a NavigationViewItem.
//
// Usage in XAML:
// <NavigationViewItem x:Uid="Shell_Main" Icon="Document" extensions:NavigationExtension.NavigateTo="AppName.ViewModels.MainViewModel" />
//
// Usage in code:
// NavigationExtension.SetNavigateTo(navigationViewItem, typeof(MainViewModel).FullName);
public sealed class NavigationExtension
{
    public static readonly AvaloniaProperty<string> NavigateToProperty =
        AvaloniaProperty.RegisterAttached<NavigationViewItem, string>("NavigateTo", typeof(NavigationExtension));

    public static string GetNavigateTo(NavigationViewItem item)
    {
        return (string)item.GetValue(NavigateToProperty);
    }

    public static void SetNavigateTo(NavigationViewItem item, string value)
    {
        item.SetValue(NavigateToProperty, value);
    }
}