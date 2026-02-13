using FluentAvalonia.UI.Controls;

namespace DailyTracker.Views;

public partial class MainView : UserControl
{
    static MainView()
    {
        LayoutStateProperty.Changed.Subscribe(OnLayoutStateChanged);
    }

    private static void OnLayoutStateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Sender is not MainView view)
        {
            return;
        }

        view.RefreshIsMini(view.Bounds.Size);
    }

    public MainView()
    {
        InitializeComponent();
    }

    public Frame GetMainFrame => mainFrame;

    public static FuncValueConverter<object, IBrush?> ContentBrushConverter => new(content => content switch
    {
        TemplatedControl control => control.Background,
        Panel panel => panel.Background,
        _ => null
    });

    public LayoutState? LayoutState
    {
        get => GetValue(LayoutStateProperty);
        set => SetValue(LayoutStateProperty, value);
    }

    public static readonly StyledProperty<LayoutState?> LayoutStateProperty =
        ResponsiveUserControl.LayoutStateProperty.AddOwner<MainView>();

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);

        if (e.WidthChanged)
        {
            RefreshIsMini(e.NewSize);
        }
    }

    private void RefreshIsMini(Size newSize)
    {
        if (LayoutState is not { } layoutState)
        {
            return;
        }

        layoutState.UpdateSize(newSize);
        ResponsiveLayoutExtensions.UpdateAll(layoutState.IsMini, newSize);
    }
}