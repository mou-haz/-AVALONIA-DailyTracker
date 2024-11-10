namespace DailyTracker.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    public Frame GetMainFrame => mainFrame;

    public static FuncValueConverter<object, IBrush?> ContentBrushConverter => new(content => content switch
    {
        TemplatedControl control => control.Background,
        Panel panel => panel.Background,
        _ => default
    });
}