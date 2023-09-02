using System.Numerics;

namespace DailyTracker.Application.ViewModels;

public sealed partial class MainShellViewModel : ShellViewModel,
    IRecipient<EntitiesAddMessage<ApplogEntity>>/*,
    IRecipient<LoadingStateMessage>*/
{
    #region NavigationItems

    private readonly NavigationItem AppLogsItem = new(typeof(AppLogsViewModel), "سجل العمليات")
    {
        IconSource = new(0xE7BA)
    };

    private readonly NavigationItem MainTabsItem = new(typeof(MainTabsHolderViewModel), "تبويبات", NavigationItems: MainTabViewModel.NavigationViewItems)
    {
        IconSource = new(0xF7ED)
    };

    private readonly NavigationItem AuxTabsItem = new(typeof(AuxTabsHolderViewModel), "تبويبات إدارية", NavigationItems: AuxTabViewModel.NavigationViewItems)
    {
        IconSource = new(0xEDE3)
    };

    private IEnumerable<NavigationItem> GetItems()
    {
        yield return new(typeof(DashboardViewModel), "لوحة المعلومات") { IconSource = new(0xE80F) };

        yield return NavigationItem.SeparatorNavigationItem;
        yield return NavigationItem.SeparatorNavigationItem;

        //foreach (var item in MainTabViewModel.NavigationViewItems)
        //{
        //    yield return item;
        //}
        yield return MainTabsItem;

        yield return NavigationItem.SeparatorNavigationItem;
        yield return NavigationItem.SeparatorNavigationItem;

        yield return AuxTabsItem;

        //foreach (var item in AuxTabViewModel.NavigationViewItems)
        //{
        //    yield return item;
        //}
    }

    private IEnumerable<NavigationItem> GetFooterItems()
    {
        yield return NavigationItem.SeparatorNavigationItem;
        yield return NavigationItem.SeparatorNavigationItem;

        yield return AppLogsItem;

        yield return NavigationItem.SeparatorNavigationItem;

        yield return new(typeof(SettingsViewModel), "الإعدادات") { IconSource = new(0xE115) };
    }

    #endregion

    public MainShellViewModel(ICommonServices commonServices, INavigationService navigationService)
        : base(commonServices, navigationService)
    {
        Items = GetItems().ToList();
        FooterItems = GetFooterItems().ToList();
    }

    private bool AfterNavigationCompensatoryChanges { get; set; } = false;

    public bool CanGoBack => _navigationService.CanGoBack;

    [ObservableProperty]
    private bool _isPaneOpen = false;

    partial void OnIsPaneOpenChanged(bool value)
    {
        Vector3 newTranslation = value
            ? new Vector3(5, 0, 0)
            : new Vector3(34, 0, 0);

        Messenger.Send(new UpdateTitlebarTranslationMessage(newTranslation));
    }

    [ObservableProperty]
    private bool visibleNotification = false;

    public IList<NavigationItem> Items { get; }

    public IList<NavigationItem> FooterItems { get; }

    [ObservableProperty]
    private object _selectedItem;
    async partial void OnSelectedItemChanged(object value)
    {
        if (AfterNavigationCompensatoryChanges)
            return;

        if (value is not NavigationItem item)
            return;

        await DecorateTask(NavigateTo(item),
            $"{Resources.Navigation} {item.Label}")
            .ConfigureAwait(false);
    }

    public async override Task LoadAsync(ShellArgs args)
    {
        await UpdateAppLogBadge().ConfigureAwait(false);

        var toSelectNavItem = Items.Concat(FooterItems)
            .Where(_ => _.ViewModel == args.ViewModel).FirstOrDefault();

        await NavigateTo(toSelectNavItem,args.Parameter).ConfigureAwait(false);

        //await UpdateSelectedNavItem(toSelectNavItem).ConfigureAwait(false);
    }

    private async Task UpdateSelectedNavItem(NavigationItem toSelectNavItem)
    {
        if (toSelectNavItem.Equals(SelectedItem))
        {
            return;
        }

        await DispatcherService.InvokeAsync(() => SelectedItem = toSelectNavItem).ConfigureAwait(false);
    }

    public async Task NavigateTo(NavigationItem item,object NavigationParameter = null)
    {
        if (item.ViewModel == _navigationService.Content?.GetType())
        {
            return;
        }

        if (NavigationParameter is null)
        {
            NavigationParameter = item.NavigationParameter;
        }

        switch (item.ViewModel.Name)
        {
            case nameof(AppLogsViewModel):
                await DispatcherService.InvokeAsync(() => _navigationService.Navigate(item.ViewModel, new GenericDetailsLoadArgs()))
                    .ConfigureAwait(false);

                await _mediator.Send(new MarkLogsAsReadCommand()).ConfigureAwait(false);

                await UpdateAppLogBadge().ConfigureAwait(false);

                break;
            default:
                await DispatcherService.InvokeAsync(() => _navigationService.Navigate(item.ViewModel, NavigationParameter))
                    .ConfigureAwait(false);
                break;
        }

        await AfterNavigation(item).ConfigureAwait(false);
    }

    private async Task AfterNavigation(NavigationItem item)
    {
        AfterNavigationCompensatoryChanges = true;
        await DispatcherService.InvokeAsync(async () =>
        {
            if (MainTabViewModel.NavigationViewItems.Contains(item))
            {
                await UpdateSelectedNavItem(MainTabsItem).ConfigureAwait(false);
            }
            else if (AuxTabViewModel.NavigationViewItems.Contains(item))
            {
                await UpdateSelectedNavItem(AuxTabsItem).ConfigureAwait(false);
            }
            else
            {
                await UpdateSelectedNavItem(item).ConfigureAwait(false);
            }

            OnPropertyChanged(nameof(CanGoBack));
        }).ConfigureAwait(false);

        AfterNavigationCompensatoryChanges = false;
    }

    private async Task UpdateAppLogBadge()
    {
        var count = await _mediator.Send(
            new GetEntitiesCountQuery<ApplogEntity>(
                new BaseRequestConfig<ApplogEntity>(
                    Where:
                    _ => !_.IsRead)))
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => AppLogsItem.UpdateBadge(count > 0 ? count : 0))
            .ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task OnGoBack(CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            ExecuteGoBack(),
            Resources.NavigatingBack).ConfigureAwait(false);
    }

    private async Task ExecuteGoBack()
    {
        if (!_navigationService.CanGoBack)
        {
            return;
        }

        await _navigationService.GoBack();

        var toSelectNavItem = Items.Concat(FooterItems).Where(_ => _.ViewModel == _navigationService.GetContentViewModelType).FirstOrDefault();
        await AfterNavigation(toSelectNavItem).ConfigureAwait(false);
    }

    public async void Receive(EntitiesAddMessage<ApplogEntity> message)
    {
        if (message.Value.Any(_ => !_.IsRead))
        {
            await UpdateAppLogBadge().ConfigureAwait(false);
        }
    }

    [RelayCommand]
    private void OnChangeNotificationsVisibility()
    {
        VisibleNotification = !VisibleNotification;
    }
}