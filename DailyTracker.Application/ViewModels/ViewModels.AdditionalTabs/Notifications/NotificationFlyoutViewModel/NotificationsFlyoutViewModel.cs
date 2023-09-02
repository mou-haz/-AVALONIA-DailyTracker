namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationFlyoutViewModel :
    ViewModelBase,
    IRecipient<EntitiesUpdateMessage<NotificationEntity>>,
    IRecipient<EntitiesDeletedMessage<NotificationEntity>>,
    IRecipient<EntitiesAddMessage<NotificationEntity>>
{

    public NotificationFlyoutViewModel(ICommonServices commonServices)
        : base(commonServices) { }

    [RelayCommand]
    private void OnSelectionChanged()
    {
        UpdateCanExecute();
    }

    void UpdateCanExecute()
    {
        DeleteSelectionCommand.NotifyCanExecuteChanged();
        MarkSelectionDoneCommand.NotifyCanExecuteChanged();
    }

    public NotificationState State => !RequiredNotificationsNode.Children.IsNullOrEmpty() switch
    {
        true => AlertsNotificationsNode.Children.IsNullOrEmpty()
        ? NotificationState.WarningAndAlert
        : NotificationState.Warning,
        false => AlertsNotificationsNode.Children.IsNullOrEmpty()
        ? NotificationState.Good
        : NotificationState.Alert,
    };

    public async Task LoadAsync()
    {
        var tokenSource = new CancellationTokenSource();
        await DecorateTask(
            async () =>
            {
                await Task.WhenAll(
                    RefreshUpcomingNotifications(tokenSource.Token),
                    RefreshRequiredNotifications(tokenSource.Token),
                    RefreshAlerts(tokenSource.Token))
                    .ConfigureAwait(false);

                await DispatcherService.InvokeAsync(() =>
                {
                    OnPropertyChanged(nameof(State));
                    UpdateCanExecute();
                }).ConfigureAwait(false);
            },
        "تحميل قوائم الإشعارات",
        tokenSource.GetCancellationCommand())
            .ConfigureAwait(false);
    }

    public override void Unload()
    {
        base.Unload();

        RequiredNotificationsNode?.Children?.Clear();
        UpcomingNotificationsNode?.Children?.Clear();
        AlertsNotificationsNode?.Children?.Clear();
    }

    protected async override Task OnRefresh(CancellationToken token)
    {
        await DecorateTask(LoadAsync(), $"{Resources.Refreshing}")
            .ConfigureAwait(false);
    }

    public async void Receive(EntitiesUpdateMessage<NotificationEntity> message)
    {
        if (message.Sender != this)
        {
            await OnRefresh(default).ConfigureAwait(false);
        }
    }

    public async void Receive(EntitiesDeletedMessage<NotificationEntity> message)
    {
        await OnRefresh(default).ConfigureAwait(false);
    }
    public async void Receive(EntitiesAddMessage<NotificationEntity> message)
    {
        await OnRefresh(default).ConfigureAwait(false);
    }
}