using DailyTracker.Base.Application.Services.Dialog;

namespace DailyTracker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var titleBar = mainView.titleBar;
        titleBar.Margin = new(titleBar.Margin.Left, titleBar.Margin.Top, 147, titleBar.Margin.Bottom);
    }

    public static FuncValueConverter<WindowState, bool> ShouldEnableMaximizeConverter { get; } =
        new(result => result is WindowState.Normal);

    public static FuncValueConverter<WindowState, bool> ShouldEnableMinimizeConverter { get; } =
        new(result => result is WindowState.Maximized);

    public static FuncValueConverter<WindowState, Thickness> WindowStateToMarginConverter { get; } = new(state =>
        state switch
        {
            WindowState.Maximized => new Thickness(8),
            _ => new Thickness(0)
        });

    public MainView GetMainView() => mainView;

    private void OnRestore(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnUnMaximize(object? sender, RoutedEventArgs e)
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
            var response = await Ioc.Default.GetRequiredService<IDialogService>().ShowMessageAsync(new(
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