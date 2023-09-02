using CommunityToolkit.Mvvm.Messaging.Messages;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class GeneralSettingsViewModel : ViewModelBase,
    ISupportMessageUnitCommunication<SettingsViewModel>,
    INavigatedTo
{
    private readonly ILocalizationService _localizationService;
    private readonly ILocalSettingsService SettingsService;

    public GeneralSettingsViewModel(ILocalSettingsService settingsService, ICommonServices commonServices, ILocalizationService localizationService)
        : base(commonServices)
    {
        SettingsService = settingsService;
        _localizationService = localizationService;

        Load();
    }

    public int NotificationRefreshMins
    {
        get => SettingsService.NotificationRefreshMins;
        set => SetProperty(SettingsService.NotificationRefreshMins, value, SettingsService, (o, v) => { o.NotificationRefreshMins = v; Messenger.Send(new NotificationSettingsUpdatedMessage()); });
    }

    public int RecentCount
    {
        get => SettingsService.RecentCount;
        set => SetProperty(SettingsService.RecentCount, value, SettingsService, (o, v) => o.RecentCount = v);
    }

    public Localities Locality
    {
        get => SettingsService.Locality;
        set => SetProperty(SettingsService.Locality, value, SettingsService, (o, v) =>
        {
            o.Locality = v;
            _localizationService.SetToLocality(value);
        });
    }

    int ISupportMessageUnitCommunication<SettingsViewModel>._commonMessageChannelId { get; set; }

    public Task OnNavigatedTo(object parameter)
    {
        Messenger.Send(new PropertyChangedMessage<bool>(this, nameof(WelcomeViewModel.IsCurrentPageValid), false, true), ((ISupportMessageUnitCommunication<SettingsViewModel>)this)._commonMessageChannelId);
        return Task.CompletedTask;
    }
}