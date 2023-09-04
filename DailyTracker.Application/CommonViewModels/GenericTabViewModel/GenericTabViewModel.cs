namespace DailyTracker.Application.ViewModels;

public abstract partial class BaseTabViewModel : RecipientViewModelBase,
    ISupportMessageUnitCommunication<TabHolderBaseViewModel>
{
    private readonly INavigationInstance NavigationManager;
    private bool IsInitialized { get; set; } = false;
    
    int ISupportMessageUnitCommunication<TabHolderBaseViewModel>._commonMessageChannelId
    {
        get;
        set;
    } = 0;

    [NotifyCanExecuteChangedFor(nameof(GoBackCommand))]
    [NotifyCanExecuteChangedFor(nameof(GoForwardCommand))]
    [ObservableProperty]
    private bool _isTabActive = false;
    
    public bool CanGoBack() => IsTabActive && NavigationManager.CanGoBack;
    public bool CanGoForward() => IsTabActive && NavigationManager.CanGoForward;

    public void SetActive(bool _isActive)
    {
        IsTabActive = _isActive;
    }

    public BaseTabViewModel(
        IDispatcherService dispatcherService,
        IMessenger messenger,
        INavigationInstance navigationManager)
        : base(dispatcherService, messenger)
    {
        NavigationManager = navigationManager;
        NavigationManager.ConfigureNavigatedToPreparationFunction(AfterNavigationTask);

        Load();

        async Task AfterNavigationTask(object content)
        {
            await DispatcherService.InvokeAsync(() =>
            {
                if (content is IPageWithViewModel pgViewModel
                    && pgViewModel.PageViewModel is ISupportMessageUnitCommunication<BaseTabViewModel> supportUnitCommunication)
                {
                    supportUnitCommunication.Initialize(GetHashCode());
                }

                Update(content);
            }).ConfigureAwait(false);
        }
    }

    [ObservableProperty]
    private string title = Resources.TabNew;

    [ObservableProperty]
    private IconSource icon = new (new Uri(@"\Assets\Tabs_icons\new_tab.png".GetFullPath()));

    public override void Load()
    {
        base.Load();

        Messenger.Register<AddTabMessage, int>(this, GetHashCode(), Receive);
        Messenger.Register<TriggerNavigationMessage, int>(this, GetHashCode(), Receive);
        Messenger.Register<TabTitleMessage, int>(this, GetHashCode(), Receive);
    }

    private void Receive(object recipient, AddTabMessage message)
    {
        Messenger.Send(message,
            ((ISupportMessageUnitCommunication<TabHolderBaseViewModel>)this)._commonMessageChannelId);
    }

    private async void Receive(object recipient, TriggerNavigationMessage message)
    {
        if (message.ListDataNavigationItem != null)
        {
            NavigationManager.SetListDataItemForNextConnectedAnimation(message.ListDataNavigationItem);
        }

        await NavigateTo(message.ViewModelType, "", message.NavigationArgument).ConfigureAwait(false);
    }

    private async void Receive(object recipient, TabTitleMessage message)
    {
       await DispatcherService.InvokeAsync(() => Title = message.Value)
            .ConfigureAwait(false);
    }

    public bool CanNavigate => NavigationManager?.CanNavigate ?? false;

    [RelayCommand]
    private async Task OnInitializeNavigation(object Frame)
    {
        NavigationManager.Initialize(Frame, !IsInitialized);
        IsInitialized = true;

        if (NavigationTarget is null)
        {
            return;
        }

        await NavigateTo(NavigationTarget.ViewModel, NavigationTarget.Label, NavigationTarget.NavigationParameter)
            .ConfigureAwait(false);

        NavigationTarget = null;
    }

    public void SetNavigationTarget(NavigationItem navigationItem)
    {
        NavigationTarget = navigationItem;
    }

    public void SetNavigationTarget(Type viewModelType, string Label, object navigationParameter = null)
    {
        SetNavigationTarget(new(viewModelType, Label, NavigationParameter: navigationParameter));
    }

    private NavigationItem NavigationTarget { get; set; }

    public async Task NavigateTo(Type viewModel, string TabName = "", object parameter = null)
    {
        //TODO: Make onnavigatedto depend on viewmodel not the view
        await NavigationWrappers(
            NavigationManager.Navigate(
                viewModel,
                parameter),
            TabName).ConfigureAwait(false);
    }

    private async Task NavigationWrappers(Task NavigationTask, string toNavigateTabName = "")
    {
        await StartLoading($"{Resources.Navigating} {toNavigateTabName}").ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => NavigationTask).ConfigureAwait(false);

        await EndLoading().ConfigureAwait(false);
    }

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private async Task OnGoBack()
    {
        await NavigationWrappers(NavigationManager.GoBack()).ConfigureAwait(false);
    }

    [RelayCommand(CanExecute = nameof(CanGoForward))]
    private async Task OnGoForward()
    {
        await NavigationWrappers(NavigationManager.GoForward()).ConfigureAwait(false);
    }

    private void Update(object _content,bool updateBackForward = true)
    {
        if (_content is not IPageWithViewModel _page || _page?.PageViewModel is not IPageViewModel _pageVM)
        {
            return;
        }

        Title = $"تبويب {_pageVM.ViewName}";

        if (!Icon.SafeEquals(_pageVM.Icon))
        {
            Icon = _pageVM.Icon;
        }

        if (updateBackForward)
        {
            GoForwardCommand.NotifyCanExecuteChanged();
            GoBackCommand.NotifyCanExecuteChanged();
        }
    }
}
