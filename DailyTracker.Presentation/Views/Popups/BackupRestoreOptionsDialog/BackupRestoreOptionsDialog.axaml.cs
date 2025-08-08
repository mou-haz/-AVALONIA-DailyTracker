using DailyTracker.Application.Notifications.ViewModel.FlyoutViewModel;
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;
using DailyTracker.Base.Application.Services.BackupRestoreService;
using MinimalMediator.Abstractions.Mediator;

namespace DailyTracker.Views;


public sealed partial class BackupRestoreOptionsDialog : Grid
{
    public IList<BackupRestoreHandlerOption> Options { get; }

    public BackupRestoreOptionsDialog(IList<BackupRestoreHandlerOption> options)
    {
        Options = options;
        InitializeComponent();
    }

    public IBackupRestoreHandler? GetHandler() =>
        ContentPresenter.Content is ObservableBackupRestoreHandlerBase observableHandler
            ? observableHandler.Source
            : null;

    public static FuncMultiValueConverter<object, ObservableBackupRestoreHandlerBase?> GetObservableHandlerForOption =
        new(args =>
        {
            var argArray = args?.AsArray();
            return argArray is [BackupRestoreHandlerOption option, BackupRestoreOptionsDialog dialog, ..]
                ? option.GetHandler()
                : null;
        });
}