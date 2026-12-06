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
        HideFullChartCommand = new RelayCommand(() =>
        {
            SwitchCharts(FullScreenChart, currentChart);
            FullScreenChart.LegendPositionAdjusted = Dock.Bottom;
            FullScreenChart.LegendTemplate = null;
            FullScreenChart.Series = null;
            FullScreenChart.SeriesGetter = null;
            FullScreenChart.Source = null;
            
            FullScreenChart.IsVisible = false;
        });
        
        ShowFullChartCommand = new RelayCommand<LiveChartWrapper>(chart =>
        {
            ArgumentNullException.ThrowIfNull(chart);
            currentChart = chart;
            
            FullScreenChart.LegendPositionAdjusted = chart.LegendPositionAdjusted;
            FullScreenChart.LegendTemplate = chart.LegendTemplate;
            SwitchCharts(chart, FullScreenChart);
            FullScreenChart.Series = chart.Series;
            FullScreenChart.SeriesGetter = chart.SeriesGetter;
            FullScreenChart.Source = chart.Source;
            
            FullScreenChart.IsVisible = true;
        });
        
        InitializeComponent();
    }
    
    public static readonly IMultiValueConverter ConditionalWidthConverter =
        new FuncMultiValueConverter<object?, double>(values =>
        {
            var list = values.ToList();
            if (list is [Rect bounds, bool isMini])
            {
                return isMini ? bounds.Height : bounds.Width;
            }
            return double.NaN; // Auto size fallback
        });

    public static readonly IMultiValueConverter ConditionalHeightConverter =
        new FuncMultiValueConverter<object?, double>(values =>
        {
            var list = values.ToList();
            if (list is [Rect bounds, bool isMini])
            {
                return isMini ? bounds.Width : bounds.Height;
            }
            return double.NaN; // Auto size fallback
        });
    
    private LiveChartWrapper? currentChart;
    public ICommand HideFullChartCommand { get; }
    public static ICommand ShowFullChartCommand { get; private set; }

    private static void SwitchCharts(LiveChartWrapper source, LiveChartWrapper destination)
    {
        var chart = source.WrappedChart;
        source.WrappedChart = null;
        destination.WrappedChart = chart;
    }
    
    public Frame GetMainFrame => mainFrame;

    public static FuncValueConverter<object, IBrush?> ContentBrushConverter => new(content => content switch
    {
        TemplatedControl control => control.Background,
        Panel panel => panel.Background,
        _ => null
    });

    public static FuncValueConverter<bool, ITransform?> IsMiniToTransformConverter => new(isMini => isMini switch
    {
        true => new RotateTransform { Angle = 90 },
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