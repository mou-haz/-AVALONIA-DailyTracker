using CommunityToolkit.Mvvm.Messaging.Messages;
using DailyTracker.Application.ApplicationOperations;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public partial class DatabaseSettingsViewModel : ViewModelBase, ISupportMessageUnitCommunication<SettingsViewModel>
{
    private readonly ILocalSettingsService SettingsService;
    private string _tempConnectionString { get; set; }
    public DatabaseSettingsViewModel(ILocalSettingsService settingsService, ICommonServices commonServices)
        : base(commonServices)
    {
        SettingsService = settingsService;
        CanExecuteDbCommands = SettingsService.Initiated;

        UpdateCurrentSettingsValues();

        Load();
    }

    private string GetAdjustedForProviderConnectionString =>
        SelectedProvider == DataProviderType.SQLite
        ? ILocalSettingsService.SqliteDbName.GetFullPath().GetAsSqliteConnectionString()
        : SqlConnectionString;

    public bool CanExecuteDbCommands { get; }

    private void UpdateCurrentSettingsValues()
    {
        SelectedProvider = SettingsService.DataProviderType;
        SqlConnectionString = SettingsService.SQLConnectionString;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLocalProvider))]
    [NotifyCanExecuteChangedFor(nameof(SaveDBChangesCommand))] 
    private DataProviderType _selectedProvider;

    /*partial void OnSelectedProviderChanged(DataProviderType oldValue, DataProviderType newValue)
    {
        if (newValue == DataProviderType.SQLite)
        {
            _tempConnectionString = SqlConnectionString;
            SqlConnectionString = ILocalSettingsService.SqliteDbName.GetFullPath().GetAsSqliteConnectionString();
        }

        if (oldValue == DataProviderType.SQLite)
        {
            SqlConnectionString = _tempConnectionString;
            _tempConnectionString = string.Empty;
        }
    }*/

    public bool IsLocalProvider => SelectedProvider == DataProviderType.SQLite;

    [ObservableProperty]
    private string _sqlConnectionString;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveDBChangesCommand))]
    private bool? _isValidSqlConnection = false;

    private async Task CheckIfValidSqlConnection()
    {
        await DispatcherService.InvokeAsync(() => IsValidSqlConnection = null).ConfigureAwait(false);
        var _newValue = await ValidateSqlConnectionAsync().ConfigureAwait(false);
        await DispatcherService.InvokeAsync(() => IsValidSqlConnection = _newValue).ConfigureAwait(false);
    }

    public int BackupInterval
    {
        get => SettingsService.BackupInterval;
        set => SetProperty(SettingsService.BackupInterval, value, SettingsService, (o, v) => { o.BackupInterval = v; Messenger.Send(new BackupSettingsUpdatedMessage()); });
    }

    public string BackupPath
    {
        get => SettingsService.BackupPath;
        set => SetProperty(SettingsService.BackupPath, value, SettingsService, (o, v) => { o.BackupPath = v; Messenger.Send(new BackupSettingsUpdatedMessage()); });
    }

    public bool RegularBackup
    {
        get => SettingsService.RegularBackup;
        set => SetProperty(SettingsService.RegularBackup, value, SettingsService, (o, v) => { o.RegularBackup = v; Messenger.Send(new BackupSettingsUpdatedMessage()); });
    }

    int ISupportMessageUnitCommunication<SettingsViewModel>._commonMessageChannelId { get; set; }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task OnResetLocalData(CancellationToken cancellationToken)
    {
        await DecorateTask(
            _mediator.Send(new ResetDbCommand(), cancellationToken),
            "إعادة ضبط قاعدة البيانات",
            ResetLocalDataCancelCommand).ConfigureAwait(false);
    }

    [RelayCommand]
    private async Task OnValidateSqlConnection()
    {
        await CheckIfValidSqlConnection().ConfigureAwait(false);
    }

    private async Task<bool> ValidateSqlConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(GetAdjustedForProviderConnectionString))
            {
                return false;
            }

            var result = await _mediator.Send(new ValidateSQLConnectionCommand(SelectedProvider, GetAdjustedForProviderConnectionString), cancellationToken)
                .ConfigureAwait(false);

            return result.Value;
        }
        catch (Exception)
        {
            return false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSaveDbChanges), IncludeCancelCommand = true)]
    private async Task OnSaveDBChanges(CancellationToken cancellationToken)
    {
        var _result = await DecorateTask<Result<bool>>(ExecuteSavingDbChanges(cancellationToken),
            "إنشاء قاعدة البيانات",
            SaveDBChangesCancelCommand,
            Result<bool>.Error()).ConfigureAwait(false);

        if (_result.IsOk && _result.Value)
        {
            // make changes to settings here to prevent any unintentional use of impending changes
            SettingsService.DataProviderType = SelectedProvider;
            SettingsService.SQLConnectionString = SqlConnectionString;
        }

        Messenger.Send(new PropertyChangedMessage<bool>(this, nameof(WelcomeViewModel.IsCurrentPageValid), !_result.Value, _result.Value), ((ISupportMessageUnitCommunication<SettingsViewModel>)this)._commonMessageChannelId);
    }

    private bool CanSaveDbChanges()
    {
        return IsLocalProvider || (IsValidSqlConnection ?? false);
    }

    private async Task<Result<bool>> ExecuteSavingDbChanges(CancellationToken cancellationToken)
    {
        var _shouldSync = await _dialogService.ShowAsync(
            ResourcesLocalizationService.LoadLocalizedResource("NotificationTitle"),
            ResourcesLocalizationService.LoadLocalizedResource("ShouldSyncNewDb"),
            ResourcesLocalizationService.LoadLocalizedResource("ConfirmPosResponse"),
            ResourcesLocalizationService.LoadLocalizedResource("ConfirmNegResponse")).ConfigureAwait(false);

        if (!_shouldSync.IsOk)
        {
            return _shouldSync;
        }

        DisableAllViews("جاري انتظار إنشاء قاعدة البيانات...");
        
        var result = await _mediator.Send(
            new CreateDatabaseForConnectionStringCommand(SelectedProvider, GetAdjustedForProviderConnectionString, _shouldSync.Value),
            cancellationToken).ConfigureAwait(false);

        EnableAllViews("تم إنشاء قاعدة البيانات");
        return result;
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task OnBackup(CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            _mediator.Send(new BackupOperation(),cancellationToken),
            Resources.BackupOperation,
            BackupCancelCommand).ConfigureAwait(false);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task OnRestore(CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            _mediator.Send(new RestoreOperationCommand(), cancellationToken),
            Resources.RestoreOperation,
            RestoreCancelCommand).ConfigureAwait(false);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task OnSync(CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            _mediator.Send(new SyncOperationCommand(), cancellationToken),
            Resources.SyncOperation,
            SyncCancelCommand).ConfigureAwait(false);
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task SelectBackupPath(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetSavePathQuery(), cancellationToken).ConfigureAwait(false);

        if (!result.IsOk || string.IsNullOrWhiteSpace(result.Value))
        {
            return;
        }

        await DispatcherService.InvokeAsync(() => BackupPath = $@"{result.Value}\LocalBackup.db").ConfigureAwait(false);
    }
}