using DailyTracker.Application.Settings.ViewModels.LoginSettings;
using DailyTracker.Base.Application.Services.NotificationService;

namespace DailyTracker.Views;

public sealed partial class LoginSettingsPage : UserControl, IPageWithViewModel
{
    public LoginSettingsPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<LoginSettingsViewModel>();
    }

    public object PageViewModel => DataContext;

    public static FuncValueConverter<bool?, NotificationSeverity?> GetSeverityFromOldPasswordCorrect = new(
        oldPasswordCorrect => oldPasswordCorrect switch
        {
            true => NotificationSeverity.Success,
            false => NotificationSeverity.Error,
            _ => null
        });

    public static FuncMultiValueConverter<string, bool> IsOldPasswordSimilarToNewPassword = new(
        passwordsToMatch =>
        {
            var argArray = passwordsToMatch.AsArray();

            var oldPassword = argArray[0];
            var newPassword = argArray[1];

            return !string.IsNullOrWhiteSpace(oldPassword) && oldPassword == newPassword;
        });
}