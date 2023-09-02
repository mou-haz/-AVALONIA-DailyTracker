using CommunityToolkit.Mvvm.Messaging.Messages;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public partial class SettingsViewModel : ObservableRecipient, IPageViewModel, INavigatedTo
{
    protected readonly INavigationInstance _navigationInstance;
    protected readonly IDispatcherService _dispatcherService;
    public SettingsViewModel(INavigationInstance navigationInstance, IDispatcherService dispatcherService)
    {
        _navigationInstance = navigationInstance;
        _navigationInstance.ConfigureNavigatedToPreparationFunction(AfterNavigationTask);

        _dispatcherService = dispatcherService;

        Messenger.Register<PropertyChangedMessage<bool>, int>(this, GetHashCode(), Receive);

        async Task AfterNavigationTask(object content)
        {
            await _dispatcherService.InvokeAsync(() =>
            {
                if (content is IPageWithViewModel pgViewModel
                    && pgViewModel.PageViewModel is ISupportMessageUnitCommunication<SettingsViewModel> supportUnitCommunication)
                {
                    supportUnitCommunication.Initialize(GetHashCode());
                }
            }).ConfigureAwait(false);
        }
    }

    protected virtual void Receive(object recipient, PropertyChangedMessage<bool> message)
    {
        
    }

    [ObservableProperty]
    private NavigationItem selectedItem;

    private object _frame = null;

    async partial void OnSelectedItemChanged(NavigationItem value)
    {
        if (value is null)
        {
            return;
        }

        await _navigationInstance.Navigate(value.ViewModel).ConfigureAwait(false);
    }

    [RelayCommand]
    public void OnInitialiazeNavigation(object frame)
    {
        _frame = frame;
    }

    public virtual IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(GeneralSettingsViewModel), ResourcesLocalizationService.LoadLocalizedResource("GeneralSettingsPage")) {IconSource = new(0xE713) };
            yield return new NavigationItem(typeof(LoginSettingsViewModel), ResourcesLocalizationService.LoadLocalizedResource("LoginSettingsPage")) {IconSource = new(0xEF58) };
            yield return new NavigationItem(typeof(DatabaseSettingsViewModel), ResourcesLocalizationService.LoadLocalizedResource("DatabaseSettingsPage")) {IconSource = new(0xE895) };
        }
    }

    public string ViewName => throw new NotImplementedException();

    public IconSource Icon => throw new NotImplementedException();

    public object NavigationArgs => SelectedItem;

    public virtual Task OnNavigatedTo(object parameter)
    {
        _navigationInstance.Initialize(_frame);

        if (parameter is NavigationItem _navItem)
        {
            //Don't check full equality, as if done after lang update will be different
            SelectedItem = NavigationItems.FirstOrDefault(_ => _.ViewModel == _navItem.ViewModel);
        }

        return Task.CompletedTask;
    }
}