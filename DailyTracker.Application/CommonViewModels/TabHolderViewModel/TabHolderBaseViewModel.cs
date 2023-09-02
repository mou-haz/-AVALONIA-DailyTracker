namespace DailyTracker.Application.ViewModels;

public abstract partial class TabHolderBaseViewModel : RecipientViewModelBase, INavigatedTo
{
    public TabHolderBaseViewModel(
        IDispatcherService dispatcherService,
        IMessenger messenger)
        : base(dispatcherService, messenger)
    {
        Load();
        OnAddTab();
    }
    protected abstract Func<BaseTabViewModel> newTabGetterFunc { get; }

    // TODO: Check why when tab is added it's the last removed one !
    // for now workaround is just make frame navigate to nothing
    // PROBLEM FROM TABVIEW ITSELF
    // https://github.com/microsoft/microsoft-ui-xaml/issues/3597
    // https://github.com/microsoft/microsoft-ui-xaml/issues/6979

    public override void Load()
    {
        base.Load();

        Messenger.Register<AddTabMessage, int>(this, GetHashCode(), Receive);
    }

    private async void Receive(object recipient, AddTabMessage message)
    {
        await AddTabWithNavigation(message.ViewModelType, message.Label, message.NavigationArgument)
            .ConfigureAwait(false);
    }

    public ObservableCollection<BaseTabViewModel> TabsList { get; set; }
            = new();

    [ObservableProperty]
    private BaseTabViewModel selectedTab;

    partial void OnSelectedTabChanging(BaseTabViewModel value)
    {
        if (SelectedTab is null)
        {
            return;
        }

        SelectedTab.IsTabActive = false;
    }

    partial void OnSelectedTabChanged(BaseTabViewModel value)
    {
        if (value is null)
        {
            return;
        }

        value.IsTabActive = true;
    }

    [RelayCommand]
    protected void OnAddTab()
    {
        var toAdd = newTabGetterFunc();
        AddTabToListAndFocus(toAdd);
    }

    protected void AddTabToListAndFocus(BaseTabViewModel newTab)
    {
        TabsList.Add(newTab);

        if (newTab is ISupportMessageUnitCommunication<TabHolderBaseViewModel> unitCommunicator)
        {
            unitCommunicator.Initialize(GetHashCode());
        }

        SelectedTab = newTab;
    }

    [RelayCommand]
    private void CloseTab(object arg)
    {
        if (arg is not BaseTabViewModel toCloseTab)
        {
            return;
        }

        TabsList.Remove(toCloseTab);
    }

    public async Task OnNavigatedTo(object parameter)
    {
        if (parameter is not NavigationItem navItem)
        {
            return;
        }

        if (!SelectedItemPreparedForNavigation())
        {
            SelectedTab.SetNavigationTarget(navItem);
            return;
        }

        await SelectedTab.NavigateTo(navItem.ViewModel, navItem.Label, GetHashCode())
            .ConfigureAwait(false);
    }

    private bool SelectedItemPreparedForNavigation()
    {
        if (!TabsList.Any())
        {
            OnAddTab();
        }

        SelectedTab ??= TabsList.Last();

        return SelectedTab.CanNavigate;
    }

    async Task AddTabWithNavigation(Type viewModelType, string Label, object navigationParameter = null)
    {
        var newTab = newTabGetterFunc();

        if (newTab.CanNavigate)
        {
            await newTab.NavigateTo(viewModelType, Label, navigationParameter)
                .ConfigureAwait(false);
        }
        else
        {
            newTab.SetNavigationTarget(viewModelType, Label, navigationParameter);
        }

        AddTabToListAndFocus(newTab);
    }
}
