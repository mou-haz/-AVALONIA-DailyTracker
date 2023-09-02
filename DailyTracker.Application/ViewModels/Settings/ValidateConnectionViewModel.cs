namespace DailyTracker.Application.ViewModels;

public sealed partial class ValidateConnectionViewModel : ViewModelBase
{
    public ValidateConnectionViewModel(ICommonServices commonServices) 
        : base(commonServices)
    {
        Result = Result.Error("Operation cancelled");
    }

    public Result Result { get; private set; }

    [ObservableProperty] 
    private string _progressStatus = null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMessage))]
    private string _message = null;

    public bool HasMessage => _message != null;

    [ObservableProperty] 
    private string _primaryButtonText;

    [ObservableProperty] 
    private string _secondaryButtonText = "Cancel";

    public async Task ExecuteAsync(string connectionString)
    {
        await Task.CompletedTask;
        //try
        //{
        //    using (var db = new SQLServerDb(connectionString))
        //    {
        //        var dbCreator = db.GetService<IDatabaseCreator>() as RelationalDatabaseCreator;
        //        if (await dbCreator.ExistsAsync())
        //        {
        //            var version = db.DbVersion.FirstOrDefault();
        //            if (version != null)
        //            {
        //                if (version.Version == SettingsService.DbVersion)
        //                {
        //                    Message = $"Database connection succeeded and version is up to date.";
        //                    Result = Result.Ok("Database connection succeeded");
        //                }
        //                else
        //                {
        //                    Message = $"Database version mismatch. Current version is {version.Version}, expected version is {SettingsService.DbVersion}. Please, recreate the database.";
        //                    Result = Result.Error("Database version mismatch");
        //                }
        //            }
        //            else
        //            {
        //                Message = $"Database schema mismatch.";
        //                Result = Result.Error("Database schema mismatch");
        //            }
        //        }
        //        else
        //        {
        //            Message = $"Database does not exists. Please, create the database.";
        //            Result = Result.Error("Database does not exist");
        //        }
        //    }
        //}
        //catch (Exception ex)
        //{
        //    Result = Result.Error("Error creating database. See details in Activity Log");
        //    Message = $"Error validating connection: {ex.Message}";
        //    LogException("Settings", "Validate Connection", ex);
        //}
        //PrimaryButtonText = "Ok";
        //SecondaryButtonText = null;
    }
}
