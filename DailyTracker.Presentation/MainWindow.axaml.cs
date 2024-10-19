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

    public static FuncValueConverter<WindowState, bool> ShouldEnableMaximizeConverter { get; } =
        new FuncValueConverter<WindowState, bool>(result => result is WindowState.Normal);

    public static FuncValueConverter<WindowState, bool> ShouldEnableMinimizeConverter { get; } =
        new FuncValueConverter<WindowState, bool>(result => result is WindowState.Maximized);

    public MainView GetMainView() => mainView;
    
    private void OnRestore(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnMinimize(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Normal;
        //make corners rounded
        ExtendClientAreaToDecorationsHint = true;
    }

    private void OnMaximize(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Maximized;
        //make corner sharp
        ExtendClientAreaToDecorationsHint = false;
    }

    private void OnClose(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}