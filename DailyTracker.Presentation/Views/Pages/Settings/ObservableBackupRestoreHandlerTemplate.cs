using DailyTracker.Base.Application.Enums.CustomProvider;
using DailyTracker.MVVM.Settings.ViewModels.Backup.Handlers;

namespace DailyTracker.Views;

public sealed class ObservableBackupRestoreHandlerTemplate : IDataTemplate
{
    public DataTemplate SQLiteTemplate { get; set; }
    public DataTemplate SQLServerTemplate { get; set; }
    public DataTemplate MySQLTemplate { get; set; }
    public DataTemplate CloudTemplate { get; set; }


    public Control? Build(object? param) => param switch
    {
        ObservableSqLiteBackupRestoreHandler => SQLiteTemplate.Build(param),
        ObservableDbBackupRestoreHandlerBase<SqlServerProvider> => SQLServerTemplate.Build(param),
        ObservableDbBackupRestoreHandlerBase<MySqlProvider> => MySQLTemplate.Build(param),
        ObservableCloudBackupRestoreHandler => CloudTemplate.Build(param),
        _ => throw new ArgumentOutOfRangeException(nameof(param), param, null)
    };

    public bool Match(object? data) => data is ObservableBackupRestoreHandlerBase;
}