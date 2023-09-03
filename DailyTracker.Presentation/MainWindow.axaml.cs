namespace DailyTracker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var _titleBar = mainView.titleBar;
        _titleBar.Margin = new(_titleBar.Margin.Left, _titleBar.Margin.Top, 147, _titleBar.Margin.Bottom);

#if DEBUG
        this.AttachDevTools();
#endif
    }
}
