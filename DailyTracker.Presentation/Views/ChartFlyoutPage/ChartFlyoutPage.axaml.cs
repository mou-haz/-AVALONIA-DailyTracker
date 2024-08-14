using System.Collections.Specialized;
using DailyTracker.Base.Application.UtilityRecords;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;
using DailyTracker.Base.Application.UtilityRecords.Enums;
using DailyTracker.Base.Application.ViewModels.ChartViewModelBase;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace DailyTracker.Presentation.Views;

public sealed partial class ChartFlyoutPage : UserControl, IPageWithViewModel<ChartFlyoutViewModelBase>
{
    enum ChartXAxisType
    {
        Datetime,
        Numeric,
        Category
    }

    private ChartXAxisType _xAxisType;
    
    public ChartFlyoutPage()
    {
        InitializeComponent();
    }

    #region Axis
    public static readonly StyledProperty<IEnumerable<Axis>> XAxisProperty = AvaloniaProperty.Register<ChartFlyoutPage, IEnumerable<Axis>>(nameof (XAxes));
    
    public IEnumerable<Axis> XAxes
    {
        get => GetValue(XAxisProperty);
        set => SetValue(XAxisProperty, value);
    }
    
    public static readonly StyledProperty<IEnumerable<Axis>> YAxisProperty = AvaloniaProperty.Register<ChartFlyoutPage, IEnumerable<Axis>>(nameof (YAxes));
    
    public IEnumerable<Axis> YAxes
    {
        get => GetValue(YAxisProperty);
        set => SetValue(YAxisProperty, value);
    }
    #endregion

    public SolidColorPaint LabelPaint => _labelPaint; 
    public SolidColorPaint _labelPaint = new SolidColorPaint(SKColors.Black)
    {
        SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold)
    };

    public SolidColorPaint LabelBackgroundPaint => _labelBackgroundPaint; 
    public SolidColorPaint _labelBackgroundPaint = new SolidColorPaint(SKColors.LightGreen)
    {
        SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold)
    };

    public IEnumerable<ChartDataPoint>? PieSource => GetValue(PieSourceProperty);

    public static readonly DirectProperty<ChartFlyoutPage, IEnumerable<ChartDataPoint>?> PieSourceProperty =
        AvaloniaProperty.RegisterDirect<ChartFlyoutPage, IEnumerable<ChartDataPoint>?>(nameof(PieSource),
            owner => owner?.PageViewModelImpl?.ChartSeries?[0].Points ?? null);
    
    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> SeriesGetter => SeriesGetterImpl;

    private IChartSeries<SkiaSharpDrawingContext>[] SeriesGetterImpl(object item)
    {
        if (PageViewModelImpl.IsPie)
        {
            if (item is not ChartDataPoint point)
            {
                return null;
            }
            
            var pieFillColor = Base.Domain.Common.Extensions.Extensions.StringToColor(point.Name.ToString());
            var pieFillPaint = new SolidColorPaint(pieFillColor.AsSKColor())
            {
                SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold)
            };

            return PageViewModelImpl.SelectedChartType switch
            {
                ChartType.Pie =>
                [
                    new PieSeries<double>
                    {
                        Values = [point.Value],

                        Name = point.Name.ToString(),

                        Fill = pieFillPaint,

                        DataLabelsPaint = LabelPaint,
                        
                        //Mapping = (point, index) => new Coordinate(index, point.Value),
                        
                        ToolTipLabelFormatter = chartPoint =>
                            point.Name + ": { " + GetAngleAsPiePercent(chartPoint.Visual.SweepAngle) + " }" +
                            Environment.NewLine +
                            point.Value
                    }
                ],
                ChartType.Dounghut =>
                [
                    new PieSeries<double>
                    {
                        Values = [point.Value],

                        Name = point.Name.ToString(),

                        Fill = pieFillPaint,

                        DataLabelsPaint = LabelPaint,
                        //Mapping = (point, index) => new Coordinate(index, point.Value),

                        ToolTipLabelFormatter = chartPoint =>
                            point.Name + ": { " + GetAngleAsPiePercent(chartPoint.Visual.SweepAngle) + " }" +
                            Environment.NewLine +
                            point.Value
                    }
                ],
                _ =>
                [
                    new PieSeries<double>
                    {
                        Values = [point.Value],

                        Name = point.Name.ToString(),

                        Fill = pieFillPaint,

                        DataLabelsPaint = LabelPaint,
                        //Mapping = (point, index) => new Coordinate(index, point.Value),

                        ToolTipLabelFormatter = chartPoint =>
                            point.Name + ": { " + GetAngleAsPiePercent(chartPoint.Visual.SweepAngle) + " }" +
                            Environment.NewLine +
                            point.Value
                    }
                ]
            };
        }
        else
        {
            if (item is not ChartLineSeries chartItem)
            {
                return null;
            }
            
            var fillColor = Base.Domain.Common.Extensions.Extensions.StringToColor(chartItem.DisplayName);
            var fillPaint = new SolidColorPaint(fillColor.AsSKColor())
            {
                FontFamily = "El Messiri"
            };

            return chartItem.ChartType switch
            {
                ChartType.Column =>
                [
                    new ColumnSeries<ChartDataPoint>
                    {
                        Stroke = new SolidColorPaint(SKColors.White, 7),

                        Values = chartItem.Points,

                        Name = chartItem.DisplayName,

                        DataLabelsPaint = LabelPaint,
                        
                        Mapping = (point, index) => _xAxisType switch
                        {
                            ChartXAxisType.Datetime => new Coordinate(((DateTime)point.Name).Ticks, point.Value),
                            ChartXAxisType.Numeric => new Coordinate(Convert.ToDouble(point.Name), point.Value),
                            ChartXAxisType.Category => new Coordinate(GetOrUpdateCategoryIndex(point), point.Value),
                            _ => throw new ArgumentOutOfRangeException()
                        },

                        Fill = fillPaint,
                    }
                ],
                ChartType.Line =>
                [
                    new LineSeries<ChartDataPoint>
                    {
                        GeometryStroke = new SolidColorPaint(SKColors.White, 3),

                        Values = chartItem.Points,

                        Name = chartItem.DisplayName,

                        LineSmoothness = 0,

                        DataLabelsPaint = LabelPaint,
                        
                        Mapping = (point, index) => _xAxisType switch
                        {
                            ChartXAxisType.Datetime => new Coordinate(((DateTime)point.Name).Ticks, point.Value),
                            ChartXAxisType.Numeric => new Coordinate(Convert.ToDouble(point.Name), point.Value),
                            ChartXAxisType.Category => new Coordinate(GetOrUpdateCategoryIndex(point), point.Value),
                            _ => throw new ArgumentOutOfRangeException()
                        },

                        GeometrySize = 10,

                        GeometryFill = fillPaint,
                    }
                ],
                ChartType.SPline =>
                [
                    new LineSeries<ChartDataPoint>
                    {
                        GeometryStroke = new SolidColorPaint(SKColors.White, 3),

                        Values = chartItem.Points,

                        Name = chartItem.DisplayName,

                        //LineSmoothness = 0,
                        DataLabelsPaint = LabelPaint,

                        Mapping = (point, index) => _xAxisType switch
                        {
                            ChartXAxisType.Datetime => new Coordinate(((DateTime)point.Name).Ticks, point.Value),
                            ChartXAxisType.Numeric => new Coordinate(Convert.ToDouble(point.Name), point.Value),
                            ChartXAxisType.Category => new Coordinate(GetOrUpdateCategoryIndex(point), point.Value),
                            _ => throw new ArgumentOutOfRangeException()
                        },

                        GeometrySize = 10,

                        GeometryFill = fillPaint,
                    }
                ],
                //ChartType.Stacked => StackedTemplate,
                //ChartType.Stacked100 => Stacked100Template,
                _ =>
                [
                    new ColumnSeries<ChartDataPoint>
                    {
                        Stroke = new SolidColorPaint(SKColors.White, 7),

                        Values = chartItem.Points,

                        Name = chartItem.DisplayName,

                        Mapping = (point, index) => _xAxisType switch
                        {
                            ChartXAxisType.Datetime => new Coordinate(((DateTime)point.Name).Ticks, point.Value),
                            ChartXAxisType.Numeric => new Coordinate(Convert.ToDouble(point.Name), point.Value),
                            ChartXAxisType.Category => new Coordinate(GetOrUpdateCategoryIndex(point), point.Value),
                            _ => throw new ArgumentOutOfRangeException()
                        },

                        Fill = fillPaint,
                    }
                ]
            };
        }

        int GetOrUpdateCategoryIndex(ChartDataPoint point)
        {
            var strName = point.Name.ToString();
            var categoryIndex = categoryAxisLabels.IndexOf(strName);

            if (categoryIndex >= 0)
            {
                return categoryIndex;
            }

            categoryIndex = categoryAxisLabels.Count;
            categoryAxisLabels.Add(strName);

            return categoryIndex;
        }
    }

    private static string GetAngleAsPiePercent(double angle)
    {
        var result = angle / 360;
        return result.ToString("P2");
    }
    
    public ChartFlyoutViewModelBase PageViewModelImpl => (DataContext as ChartFlyoutViewModelBase)!;
    
    //TODO: using OxyPlot ??
    public Task SetViewModelImpl(ChartFlyoutViewModelBase viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        viewModel.PropertyChanged += OnContextPropertyChanged;
        AttachChartSeriesListener();
        
        return Task.CompletedTask;
    }

    private void OnContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        HandleXAxisPropertyChanged(e);
        HandleSeriesChartYAxisPropertyChanged(e);
        HandleIsPieChanged(e);
    }

    private void HandleIsPieChanged(PropertyChangedEventArgs propertyChangedEventArgs)
    {
        if (propertyChangedEventArgs.PropertyName != nameof(PageViewModelImpl.ChartSeries))
        {
            return;
        }

        AttachChartSeriesListener();
    }

    private void AttachChartSeriesListener()
    {
        var weakListener = new WeakEventListener<ChartFlyoutPage, object?, NotifyCollectionChangedEventArgs>(this)
        {
            OnEventAction = (instance, sender, args) =>
            {
                if (instance.PageViewModelImpl is { IsPie: true, ChartSeries.Count: 1 })
                {
                    RaisePropertyChanged(PieSourceProperty,null,  instance.PageViewModelImpl.ChartSeries[0].Points);
                }

            },
            OnDetachAction = (listener) => PageViewModelImpl.ChartSeries.CollectionChanged -= listener.OnEvent,
        };

        PageViewModelImpl.ChartSeries.CollectionChanged += weakListener.OnEvent;
    }

    private void HandleSeriesChartYAxisPropertyChanged(PropertyChangedEventArgs propertyChangedEventArgs)
    {
        if (propertyChangedEventArgs.PropertyName != nameof(ChartFlyoutViewModelBase.SeriesChartYAxis))
        {
            return;
        }

        YAxes =
        [
            new Axis
            {
                LabelsPaint = new SolidColorPaint(SKColors.Wheat, 8),
                Name = PageViewModelImpl.SeriesChartYAxis,
            }
        ];
    }

    private void HandleXAxisPropertyChanged(PropertyChangedEventArgs propertyChangedEventArgs)
    {
        if (propertyChangedEventArgs.PropertyName != nameof(ChartFlyoutViewModelBase.XAxisProperty))
        {
            return;
        }

        Axis newAxis;

        if (PageViewModelImpl.XAxisProperty.PropertyType.IsTypeOrNullableType<DateTime>())
        {
            var intervalSpan = PageViewModelImpl.Percision switch
            {
                DateTimePercision.Exact => TimeSpan.FromMinutes(1),
                DateTimePercision.Hour => TimeSpan.FromHours(1),
                DateTimePercision.Day => TimeSpan.FromDays(1),
                DateTimePercision.Week => TimeSpan.FromDays(7),
                DateTimePercision.Month => TimeSpan.FromDays(30.4375),
                DateTimePercision.Year => TimeSpan.FromDays(365.25),
                _ => TimeSpan.FromDays(30.4375)
            };
            
            var intervalFormat = PageViewModelImpl.Percision switch
            {
                DateTimePercision.Exact => "dd - MM - yy - hh:mm",
                DateTimePercision.Hour => "dd - MM - yy - hh:mm",
                DateTimePercision.Day => "dd - MMM - yy",
                DateTimePercision.Week => "dd - MMM - yy",
                DateTimePercision.Month => "MMM - yy",
                DateTimePercision.Year => "yyyy",
                _ => "MMM - yy"
            };

            newAxis = new DateTimeAxis(intervalSpan, dateTime => dateTime.ToString(intervalFormat))
            {
                LabelsPaint = new SolidColorPaint(SKColors.Wheat, 8),
                Name = PageViewModelImpl.SeriesChartXAxis,
                //CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
                LabelsAlignment = Align.Start,
                //CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
                //CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
                Position = AxisPosition.Start,
                Padding = new Padding(5, 0)
                // MinLimit = DateTime.Now.AddYears(-1).Ticks,
                // MaxLimit = DateTime.Now.AddYears(1).Ticks,
            };
            
            _xAxisType = ChartXAxisType.Datetime;
        }
        else if (PageViewModelImpl.XAxisProperty.PropertyType.IsNumericType())
        {
            newAxis = new Axis
            {
                LabelsPaint = new SolidColorPaint(SKColors.Wheat, 8),
                Name = PageViewModelImpl.SeriesChartXAxis,
                //CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
                //CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
                //CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
                CrosshairSnapEnabled = true,
                Padding = new Padding(0),
            };
            
            _xAxisType = ChartXAxisType.Numeric;
        }
        else
        {
            categoryAxisLabels.Clear();
            newAxis = new Axis
            {
                Labeler = index =>
                    index > categoryAxisLabels.Count || index < 0 ? string.Empty : categoryAxisLabels[(int)index],
                LabelsPaint = new SolidColorPaint(SKColors.Wheat, 8),
                Name = PageViewModelImpl.SeriesChartXAxis,
                //CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
                LabelsAlignment = Align.Middle,
                //CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
                //CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
                CrosshairSnapEnabled = true,
                Position = AxisPosition.Start,
                Padding = new Padding(5, 0),
            };
            
            _xAxisType = ChartXAxisType.Category;
        }

        XAxes = [newAxis];
    }
    
    private static readonly IList<string> categoryAxisLabels = new List<string>();

    /*
    private async void Start(object sender, RoutedEventArgs e)
    {
        var StopWatch = Stopwatch.StartNew();

        await ViewModel.LoadResultCommand.TryExecuteAsync();

        startOne.Text = "Elapsed_1: " + StopWatch.ElapsedMilliseconds + " ms";
    }

    private async void Start_2(object sender, RoutedEventArgs e)
    {
        var StopWatch = Stopwatch.StartNew();

        await ViewModel.LoadResult_2Command.TryExecuteAsync();

        startTwo.Text = "Elapsed_2: " + StopWatch.ElapsedMilliseconds + " ms";
    }*/
}
