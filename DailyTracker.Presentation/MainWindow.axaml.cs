namespace DailyTracker.Views;

public partial class MainWindow : Avalonia.Controls.Window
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

    public static FuncValueConverter<WindowState, Thickness> WindowStateToMarginConverter { get; } = new(
        state => state switch
        {
            WindowState.Maximized => new Thickness(8),
            _ => new Thickness(0)
        });

    public MainView GetMainView() => mainView;

    private void OnRestore(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnMinimize(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Normal;
    }

    private void OnMaximize(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Maximized;
    }

    private async void OnClose(object? sender, RoutedEventArgs e)
    {
        try
        {
            var response = await Ioc.Default.GetRequiredService<IDialogService>().ShowAsync(new(
                SharedUI.Strings.Resources.Warning,
                SharedUI.Strings.Resources.AppWillExit,
                SharedUI.Strings.Resources.Ok,
                null,
                SharedUI.Strings.Resources.Cancel,
                null));

            if (response)
            {
                Close();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MainWindow] Close Dialog:: {ex.GetExceptionDescription()}");
        }
    }
}