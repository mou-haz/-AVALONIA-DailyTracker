using DailyTracker.Application.Settings.ViewModels.LoginSettings;
using DailyTracker.Base.Application.Services.NotificationService;

namespace DailyTracker.Views;

public sealed partial class LoginSettingsPage : UserControl, IPageWithViewModel<LoginSettingsViewModel>
{
    public LoginSettingsPage()
    {
        InitializeComponent();
    }

    public LoginSettingsViewModel PageViewModelImpl => DataContext as LoginSettingsViewModel;
    public Task SetViewModelImpl(LoginSettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }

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