using DailyTracker.Controls;

namespace DailyTracker.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    public TitleBar GetTitleBar => titleBar;
    public Frame GetMainFrame => mainFrame;
}
