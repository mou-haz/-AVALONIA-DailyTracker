using DailyTracker.Base.Application.Services.BackupRestore;
using DailyTracker.MVVM.Settings.ViewModels.Backup.Handlers;
using DailyTracker.MVVM.Settings.ViewModels.Backup.Options;

namespace DailyTracker.Views;


public sealed partial class BackupRestoreOptionsDialog : Grid
{
    public IList<BackupRestoreHandlerOption> Options { get; }

    public BackupRestoreOptionsDialog(IList<BackupRestoreHandlerOption> options)
    {
        Options = options;
        InitializeComponent();
    }

    public IBackupRestoreHandler? GetDialogResult() =>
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