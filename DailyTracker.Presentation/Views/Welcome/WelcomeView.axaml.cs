namespace DailyTracker.Views;

public sealed partial class WelcomeView : UserControl, IPageWithViewModel
{
    public WelcomeView()
    {
        InitializeComponent();
        
        var welcomeViewModel = Ioc.Default.GetRequiredService<WelcomeViewModel>();
        welcomeViewModel.OnInitialiazeNavigation(rootFrame);
        DataContext = welcomeViewModel;
    }

    public object PageViewModel => DataContext;
}