using DailyTracker.Application.ApplicationOperations;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class TitlebarViewModel : ObservableRecipient,
    IRecipient<NotificationSettingsUpdatedMessage>,
    IRecipient<NotificationUpdated>,
    IRecipient<EntitiesUpdateMessage<NotificationEntity>>,
    IRecipient<EntitiesAddMessage<NotificationEntity>>,
    IRecipient<EntitiesDeletedMessage<NotificationEntity>>,
    IRecipient<EntitiesUpdateMessage<TodoEntity>>,
    IRecipient<EntitiesAddMessage<TodoEntity>>,
    IRecipient<EntitiesDeletedMessage<TodoEntity>>,
    IRecipient<EntitiesUpdateMessage<FinanceEntity>>,
    IRecipient<EntitiesAddMessage<FinanceEntity>>,
    IRecipient<EntitiesDeletedMessage<FinanceEntity>>, 
    IRecipient<BackupSettingsUpdatedMessage>,
    IRecipient<UpdateTitlebarTranslationMessage>,
    IRecipient<AppInitializedMessage>
{
    private Timer notificationTimer;

    private Timer backupTimer;

    private async Task SetBackupTimer(Timer value)
    {
        await DispatcherService.InvokeAsync(() => backupTimer = value).ConfigureAwait(false);
    }

    private async Task SetNotificationTimer(Timer value)
    {
        await DispatcherService.InvokeAsync(() => notificationTimer = value).ConfigureAwait(false);
    }

    private readonly IDispatcherService DispatcherService;

    private readonly IMediator Mediator;

    [ObservableProperty]
    private NotificationState titlebarNotificationState;

    [ObservableProperty]
    private int requiredCount;
    
    [ObservableProperty]
    private int alertCount;

    [ObservableProperty]
    private bool isInitialized = false;

    [ObservableProperty]
    private System.Numerics.Vector3 translation = new(34, 0, 0);

    public TitlebarViewModel(IDispatcherService dispatcherService,
        IMessenger messenger,
        IMediator mediator,
        bool isActive = true)
        : base(messenger)
    {
        IsActive = isActive;

        DispatcherService = dispatcherService;
        Mediator = mediator;

        UpdateNotificationsTimer();
        UpdateBackupTimer();
    }

    public async void Receive(AppInitializedMessage message)
    {
        await DispatcherService.InvokeAsync(() => IsInitialized = message.Value);
    }

    public async void Receive(UpdateTitlebarTranslationMessage message)
    {
        await DispatcherService.InvokeAsync(() => Translation = message.Value);
    }

    public void Receive(NotificationSettingsUpdatedMessage message)
    {
        UpdateNotificationsTimer();
    }

    public void Receive(BackupSettingsUpdatedMessage message)
    {
        UpdateBackupTimer();
    }

    private async void UpdateNotificationsTimer()
    {
        await SetNotificationTimer(
            new Timer(
                async arg =>
                {
                    await UpdateRequiredNotificationsCount().ConfigureAwait(false);
                    await UpdateAlertCount().ConfigureAwait(false);
                },
                null,
                TimeSpan.Zero,
                TimeSpan.FromMinutes(await Mediator.Send(new GetSettingsQuery<double>(nameof(ILocalSettingsService.NotificationRefreshMins))).ConfigureAwait(false))))
            .ConfigureAwait(false);
    }

    private async void UpdateBackupTimer()
    {
        if (!await Mediator.Send(new GetSettingsQuery<bool>(nameof(ILocalSettingsService.RegularBackup))).ConfigureAwait(false))
        {
            await SetBackupTimer(null).ConfigureAwait(false);
            return;
        }

        await SetBackupTimer(
            new Timer(arg =>
            Task.Run(async () =>
            {
                var savePath = await Mediator.Send(new GetSettingsQuery<string>(nameof(ILocalSettingsService.BackupPath))).ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(savePath) )
                {
                    return;
                }

                var tempName = savePath + $"{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")}_temp";
                //var FinalSavePath  = Path.Combine(savePath,"LocalBackup.db");
                await Mediator.Send(new ExecuteBackupOperationCommand(tempName), default).ConfigureAwait(false);
                
                File.Delete(savePath);
                File.Move(tempName, savePath);
            }),
            null,
            TimeSpan.Zero,
            TimeSpan.FromMinutes(await Mediator.Send(new GetSettingsQuery<double>(nameof(ILocalSettingsService.BackupInterval))).ConfigureAwait(false))))
            .ConfigureAwait(false);
    }

    private async Task UpdateRequiredNotificationsCount(NotificationUpdated update)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            RequiredCount = update.NotificationUpdateStruct.Required;
            //TitlebarNotificationState = update.NotificationUpdateStruct.State;
            UpdateBadgeIcon();
        }).ConfigureAwait(false);
        await SyncNotificationState().ConfigureAwait(false);
    }

    private async Task UpdateRequiredNotificationsCount()
    {
        var _newCount = await Mediator.Send(
                new GetEntitiesCountQuery<NotificationEntity>(
                    new BaseRequestConfig<NotificationEntity>(
                        //Where: _ => !_.Done
                        Where: _ => _.Required
                        ))).ConfigureAwait(false);
        
        await DispatcherService.InvokeAsync(() =>
        {
            RequiredCount = _newCount;
            UpdateBadgeIcon();
        }).ConfigureAwait(false);

        await SyncNotificationState().ConfigureAwait(false);
    }

    private async Task UpdateAlertCount()
    {
        var _todoAlertCount = await Mediator.Send(
                new GetEntitiesCountQuery<TodoEntity>(
                    new BaseRequestConfig<TodoEntity>(
                        Where: _ => _.Required
                        ))).ConfigureAwait(false);
        
        var _financeAlertCount = await Mediator.Send(
                new GetEntitiesCountQuery<FinanceEntity>(
                    new BaseRequestConfig<FinanceEntity>(
                        Where: _ => _.Required
                        ))).ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() =>
        {
            AlertCount = _todoAlertCount + _financeAlertCount;

        }).ConfigureAwait(false);

        await SyncNotificationState().ConfigureAwait(false);
    }

    private async Task SyncNotificationState()
    {
        await DispatcherService.InvokeAsync(
            () =>
            {
                TitlebarNotificationState = RequiredCount switch
                {
                    > 0 => AlertCount > 0
                    ? NotificationState.WarningAndAlert
                    : NotificationState.Warning,
                    _ => AlertCount > 0
                    ? NotificationState.Alert
                    : NotificationState.Good,
                };
            })
            .ConfigureAwait(false);
    }

    public async void Receive(NotificationUpdated message)
    {
        await UpdateRequiredNotificationsCount(message).ConfigureAwait(false);
    }

    public async void Receive(EntitiesUpdateMessage<NotificationEntity> message)
    {
        await UpdateRequiredNotificationsCount().ConfigureAwait(false);
    }
    public async void Receive(EntitiesAddMessage<NotificationEntity> message)
    {
        await UpdateRequiredNotificationsCount().ConfigureAwait(false);
    }
    public async void Receive(EntitiesDeletedMessage<NotificationEntity> message)
    {
        await UpdateRequiredNotificationsCount().ConfigureAwait(false);
    }

    public async void Receive(EntitiesUpdateMessage<TodoEntity> message)
    {
        await UpdateAlertCount().ConfigureAwait(false);
    }
    public async void Receive(EntitiesAddMessage<TodoEntity> message)
    {
        await UpdateAlertCount().ConfigureAwait(false);
    }
    public async void Receive(EntitiesDeletedMessage<TodoEntity> message)
    {
        await UpdateAlertCount().ConfigureAwait(false);
    }
    public async void Receive(EntitiesUpdateMessage<FinanceEntity> message)
    {
        await UpdateAlertCount().ConfigureAwait(false);
    }
    public async void Receive(EntitiesAddMessage<FinanceEntity> message)
    {
        await UpdateAlertCount().ConfigureAwait(false);
    }
    public async void Receive(EntitiesDeletedMessage<FinanceEntity> message)
    {
        await UpdateAlertCount().ConfigureAwait(false);
    }

    [RelayCommand]
    private void OnRefresh()
    {
        Messenger.Send(new RefreshMessage());
    }

    private void UpdateBadgeIcon()
    {
        //if (!RuntimeHelper.IsMSIX)
        {
            return;
        }

        //TODO: Taskbar IconBadge
        //if (RequiredCount > 0)
        //{
        //    var badgeXml = BadgeUpdateManager.GetTemplateContent(BadgeTemplateType.BadgeNumber);
        //    var badgeElement = badgeXml.SelectSingleNode("badge") as XmlElement;

        //    badgeElement.SetAttribute("value", RequiredCount.ToString());
        //    var badgeNotification = new BadgeNotification(badgeXml);

        //    BadgeUpdateManager.CreateBadgeUpdaterForApplication().Update(badgeNotification);
        //}
        //else
        //{
        //    BadgeUpdateManager.CreateBadgeUpdaterForApplication().Clear();
        //}
    }
}