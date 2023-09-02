using CommunityToolkit.Mvvm.Messaging.Messages;
using DailyTracker.Application.ApplicationOperations;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class WelcomeViewModel : SettingsViewModel
{
    private readonly INavigationService _navigationService;
    private readonly IMediator _mediator;

    private ShellArgs _tempShellArgs = null;

    public WelcomeViewModel(
        IDispatcherService dispatcherService,
        INavigationInstance navigationInstance,
        IMediator mediator,
        INavigationService navigationService)
        : base(navigationInstance, dispatcherService)
    {
        _navigationService = navigationService;
        _mediator = mediator;

        NavigationItems =
            new List<NavigationItem>()
            {
                new NavigationItem(
                    typeof(DatabaseSettingsViewModel),
                    ResourcesLocalizationService.LoadLocalizedResource("DatabaseSettingsPage"))
                {
                    IconSource = new(0xE895)
                },

                new NavigationItem(
                    typeof(PersonalInformationSettingsViewModel),
                    ResourcesLocalizationService.LoadLocalizedResource("PersonalSettingsPage"))
                {
                    IconSource = new(0xE716)
                },

                new NavigationItem(
                    typeof(LoginSettingsViewModel),
                    ResourcesLocalizationService.LoadLocalizedResource("LoginSettingsPage"))
                {
                    IconSource = new(0xEF58)
                },

                new NavigationItem(
                    typeof(GeneralSettingsViewModel),
                    ResourcesLocalizationService.LoadLocalizedResource("GeneralSettingsPage"))
                {
                    IconSource = new(0xE713)
                },
            };
    }

    public override List<NavigationItem> NavigationItems { get; }

    public bool IsCurrentPageValid { get; set; } = false;
    
    protected override void Receive(object recipient, PropertyChangedMessage<bool> message)
    {
        base.Receive(recipient, message);
        if (message.PropertyName == nameof(IsCurrentPageValid))
        {
            UpdatePageValidity(message);
        }
    }

    private async Task UpdatePageValidity(PropertyChangedMessage<bool> message)
    {
        await _dispatcherService.InvokeAsync(() =>
        {
            IsCurrentPageValid = message.NewValue;
            OnPropertyChanged(nameof(IsCurrentPageValid));

            if (IsFinalPage)
            {
                OnPropertyChanged(nameof(IsFinalPage));
                InitializeAppCommand.NotifyCanExecuteChanged();
            }
            else
            {
                GoToNextPageCommand.NotifyCanExecuteChanged();
            }

        }).ConfigureAwait(false);
    }

    public bool IsFinalPage => SelectedItem.SafeEquals(NavigationItems.Last());

    [RelayCommand(CanExecute = nameof(CanGoToNextPage))]
    private async Task OnGoToNextPage()
    {
        var _toIndex = SelectedItem is null ? 0 : NavigationItems.IndexOf(SelectedItem) + 1;
        SelectedItem = NavigationItems[_toIndex];

        await _dispatcherService.InvokeAsync(() => IsCurrentPageValid = false || IsFinalPage).ConfigureAwait(false);
    }

    [RelayCommand(CanExecute = nameof(CanInitializeApp))]
    private async Task OnInitializeApp(CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new UpdateSettingsCommand(
                new Tuple<string, object>(nameof(ILocalSettingsService.Initiated), true)),
            cancellationToken).ConfigureAwait(false);

        //await HM_Manager.Email().SendMailAsync(HM_Manager.EMessage(Settings.Email, HM_Manager.GetBody(Settings.Name, Settings.Serialnumber, Settings.Address, Settings.Phone, Settings.Email, Settings.Mainpassword, Settings.Webpage), "DailyCompanion WINUI Corp,Inc for personal use apps, خدمة عملاء"));

        Messenger.Send(new AppInitializedMessage(true));

        await _dispatcherService.InvokeAsync(() => _navigationService.Navigate(typeof(MainShellViewModel), _tempShellArgs))
            .ConfigureAwait(false);
    }

    private bool CanInitializeApp() => IsFinalPage && IsCurrentPageValid;

    private bool CanGoToNextPage() => !IsFinalPage && IsCurrentPageValid;

    public async override Task OnNavigatedTo(object parameter)
    {
        await base.OnNavigatedTo(parameter).ConfigureAwait(false);

        if (parameter is ShellArgs _args)
        {
            _tempShellArgs = _args;
        }

        if (SelectedItem is null)
        {
            await OnGoToNextPage().ConfigureAwait(false);
        }
    }
}
