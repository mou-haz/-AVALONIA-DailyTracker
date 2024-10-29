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
    
    private bool _mouseDownForWindowMoving = false;
    private PointerPoint _originalPoint;

    private void InputElement_OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_mouseDownForWindowMoving) return;

        PointerPoint currentPoint = e.GetCurrentPoint(this);
        Position = new PixelPoint(Position.X + (int)(currentPoint.Position.X - _originalPoint.Position.X),
            Position.Y + (int)(currentPoint.Position.Y - _originalPoint.Position.Y));
    }

    private void InputElement_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (WindowState == WindowState.Maximized || WindowState == WindowState.FullScreen) return;

        _mouseDownForWindowMoving = true;
        _originalPoint = e.GetCurrentPoint(this);
    }

    private void InputElement_OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _mouseDownForWindowMoving = false;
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