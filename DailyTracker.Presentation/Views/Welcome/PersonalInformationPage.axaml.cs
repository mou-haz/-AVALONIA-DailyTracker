using DailyTracker.Application.Welcome;

namespace DailyTracker.Views;

public sealed partial class PersonalInformationPage : UserControl, IPageWithViewModel
{
    public PersonalInformationPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetRequiredService<PersonalInformationSettingsViewModel>();
    }

    public object PageViewModel => DataContext;
}