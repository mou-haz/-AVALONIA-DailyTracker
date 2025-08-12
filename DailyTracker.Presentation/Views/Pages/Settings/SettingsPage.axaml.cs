using System.Diagnostics.CodeAnalysis;
using DailyTracker.Base.Application.Navigation;
using DailyTracker.MVVM.Settings.ViewModels.HomeViewModel;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class SettingsPage : UserControl, IPageWithViewModel<SettingsViewModel>
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    public SettingsViewModel? PageViewModelImpl => DataContext as SettingsViewModel;

    public Task SetViewModelImpl(SettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        viewModel.OnInitialiazeNavigation(rootFrame);
        
        navView.UpdateLayout();

        return Task.CompletedTask;
    }

    private void OnNavigationItemSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (PageViewModelImpl is not null && tabsSearchBox.SelectedItem is INavigationItem navItem)
        {
            PageViewModelImpl.SelectedItem = navItem;
        }
    }

    [field: AllowNull, MaybeNull]
    public static AutoCompleteFilterPredicate<object?> SettingsNavMenuItemFilter => field ??= (searchTerm, item) =>
        item is INavigationItem navItem &&
        navItem.Label.Contains(searchTerm, StringComparison.InvariantCultureIgnoreCase);
}