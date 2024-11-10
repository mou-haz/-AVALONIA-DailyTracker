using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Application.Todos.Models.TodoTimelines;

namespace DailyTracker.Controls;

public class ComparableRange : TemplatedControl
{
    protected record PointRangePair(SimplePoint Point, TimelineRange Range);

    private const double DefaultEllipseSize = 20;
    private const double ellipseLineTopDifference = .2;
    private const double lineThicknessFactor = 2d / 3;
    private double rectTop = ellipseLineTopDifference * DefaultEllipseSize;
    private Canvas canvas;
    private const double _endSafeMarginPercent = 0.04;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        canvas = (e.NameScope.Find("canvas") as Canvas)!;
        UpdateCanvasMinSize();

        canvas.SizeChanged += (_, _) =>
        {
            Refresh();
        };

        Refresh();
    }

    private void UpdateCanvasMinSize()
    {
        canvas.MinHeight = EllipseSize * 1.25;
        canvas.MinWidth = EllipseSize * 1.25;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SourceProperty)
        {
            OnSourceChanged(change.OldValue as IEnumerable<TimelineRange>, change.NewValue as IEnumerable<TimelineRange>);
        }
        else if (change.Property == OrientationProperty)
        {
            OnOrientationChanged((Orientation)change.NewValue);
        }
        else if (change.Property == EllipseSizeProperty)
        {
            OnEllipseSizeChanged((double)change.NewValue);
        }
    }

    #region EndMarginPercent
    public double EndMarginPercent
    {
        get => GetValue(EndMarginPercentProperty);
        set => SetValue(EndMarginPercentProperty, value);
    }

    public static readonly StyledProperty<double> EndMarginPercentProperty =
        AvaloniaProperty.Register<ComparableRange, double>(
            nameof(EndMarginPercent),
            _endSafeMarginPercent);
    #endregion

    #region Orientation
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<ComparableRange, Orientation>(
            nameof(Orientation));
   
    private void OnOrientationChanged(Orientation value)
    {
        Refresh();
        colorArrayToBrushConverter = value switch
        {
            Orientation.Horizontal => new ColorArrayToHorizontalLinearBrushConverter(),
            Orientation.Vertical => new ColorArrayToVerticalLinearBrushConverter(),
            _ => throw new Exception("[ComparableRange] Non handled Orientation")
        };
    }
    #endregion

    #region Source
    public IEnumerable<TimelineRange> Source
    {
        get => GetValue(SourceProperty);
        set
        {
            SetValue(SourceProperty, value);
        }
    }
    
    public static StyledProperty<IEnumerable<TimelineRange>> SourceProperty =
        AvaloniaProperty.Register<Controls.ComparableRange, IEnumerable<TimelineRange>>(
            nameof(Source));
   
    protected virtual void OnSourceChanged(IEnumerable<TimelineRange> oldValue, IEnumerable<TimelineRange> newValue)
    {
        Refresh();
    }
    #endregion

    #region EllipseSize
    public double EllipseSize
    {
        get => GetValue(EllipseSizeProperty);
        set
        {
            SetValue(EllipseSizeProperty, value);
        }
    }

    public static readonly StyledProperty<double> EllipseSizeProperty =
        AvaloniaProperty.Register<Controls.ComparableRange, double>(
            nameof(EllipseSize),
            DefaultEllipseSize);
  
    private void OnEllipseSizeChanged(double value)
    {
        rectTop = ellipseLineTopDifference * value;
        Thickness ??= value * lineThicknessFactor;
        UpdateCanvasMinSize();
    }
    #endregion

    #region Thickness
    public double? Thickness
    {
        get => GetValue(ThicknessProperty);
        set => SetValue(ThicknessProperty, value);
    }

    public static readonly StyledProperty<double?> ThicknessProperty =
        AvaloniaProperty.Register<Controls.ComparableRange, double?>(
            nameof(Thickness));
    #endregion

    #region TooltipTemplate
    public DataTemplate TooltipTemplate
    {
        get => (DataTemplate)GetValue(TooltipTemplateProperty);
        set => SetValue(TooltipTemplateProperty, value);
    }

    public static StyledProperty<DataTemplate> TooltipTemplateProperty =
        AvaloniaProperty.Register<Controls.ComparableRange, DataTemplate>(
            nameof(TooltipTemplate));
    #endregion

    protected void Refresh()
    {
        var newSource = Source?.AsArray();
        if (newSource is null || newSource.Length == 0)
        {
            return;
        }

        RefreshPoints(newSource);
    }

    private void RefreshPoints(ICollection<TimelineRange> Ranges)
    {
        if (canvas is null)
        {
            return;
        }

        //11% of length end margin
        canvas.Children.Clear();
        List<SimplePoint> currentlyHolding = [];
        ClearShapesCache();

        HandleRanges(Ranges, currentlyHolding);
    }

    private void HandleRanges(ICollection<TimelineRange> Ranges, List<SimplePoint> currentlyHolding)
    {
        (var maxSize, var arrangeLineAction, var arrangeEllipseAction) = GetOrientationSpecifics();

        var overlapFactor = EllipseSize / maxSize;

        var points = Ranges.SelectMany(range => range.Points, (range, point) => new PointRangePair(point, range))
            .GroupBy(point => (int)(point.Point.ComparableValue / overlapFactor))
            .OrderBy(group => group.Key)
            .ToArray()
            .AsSpan();

        double? previous = null;
        foreach (var point in points)
        {
            previous = HandlePoint(currentlyHolding, previous, point, arrangeLineAction, arrangeEllipseAction);
        }
    }

    protected (double, Action<double, double, Layoutable>, Action<double, Layoutable>) GetOrientationSpecifics() => Orientation switch
    {
        Orientation.Horizontal => (canvas.Bounds.Width * (1 - EndMarginPercent), ArrangeRectangleForHorizontal, ArrangeEllipseHorizontal),
        Orientation.Vertical => (canvas.Bounds.Height * (1 - EndMarginPercent), ArrangeRectangleForVertical, ArrangeEllipseVertical),
        _ => throw new Exception("[ComparableRange] Non handled Orientation")
    };

    private void ClearShapesCache()
    {
        foreach (var pair in shapesCache)
        {
            foreach (var point in pair.Value.Item2)
            {
                point.PropertyChanged -= pair.Value.Item1.OnEvent;
            }
        }

        shapesCache = [];
        comparableShapesDictionary = [];
    }

    protected Dictionary<Shape, (WeakEventListener<Shape, object, PropertyChangedEventArgs>, IList<SimplePoint>)> shapesCache = [];
    protected SortedDictionary<int,IList<Shape>> comparableShapesDictionary = [];

    private double? HandlePoint(List<SimplePoint> currentlyHolding, double? previous,
        IGrouping<int, PointRangePair> point, Action<double, double, Layoutable> ArrangeLineAction,
        Action<double, Layoutable> ArrangeEllipseAction)
    {
        //Key = ComparableValue * MaxSize / EllipseSize 
        var current = point.Key * EllipseSize;

        if (previous is not null)
        {
            ArrangeRectangle(currentlyHolding, point.Key, previous.Value, current, ArrangeLineAction);
        }

        previous = current;

        HandleCurrentlyHolding(currentlyHolding, point);
        ArrangeEllipse(point, current, ArrangeEllipseAction);

        return previous;
    }

    protected static void HandleCurrentlyHolding(IList<SimplePoint> currentlyHolding, IGrouping<int, PointRangePair> point)
    {
        foreach (var pair in point)
        {
            switch (pair.Point.PointType)
            {
                case PointType.Start:
                    var toAdd = pair.Range.Points.OrderBy(point => point.PointType);
                    var firstIndex = (int)Math.Ceiling(currentlyHolding.Count / 2d);
                    var counter = 0; 

                    foreach (var item in toAdd)
                    {
                        currentlyHolding.Insert(firstIndex + counter++, item);
                    }

                    break;
                case PointType.End:
                    var toRemove = pair.Range.Points;
                    foreach (var _point in toRemove)
                    {
                        currentlyHolding.Remove(_point);
                    }

                    break;
                default:
                    break;
            }
        }
    }

    protected void ArrangeRectangle(List<SimplePoint> currentlyHolding, int comparable, double previous, double current, Action<double, double, Layoutable> ArrangeAction)
    {
        //line isn't arranged correctly?
        var toAddLine = new Rectangle()
        {
            Fill = (Brush)colorArrayToBrushConverter.Convert(currentlyHolding.Select(current => current.Foreground),
                typeof(Brush), null, CultureInfo.CurrentCulture),
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
        };

        var weakListener = new WeakEventListener<Shape, object, PropertyChangedEventArgs>(toAddLine)
        {
            OnEventAction = (instance, sender, args) =>
            {
                UpdateFillForShape(instance);
            }
        };

        var currentPoints = currentlyHolding.Select(
            point =>
            {
                point.PropertyChanged += weakListener.OnEvent;
                return point;
            })
            .ToList();

        if (TooltipTemplate?.Build(currentPoints) is StyledElement tooltipContent)
        {
            tooltipContent.DataContext = currentPoints;
            ToolTip.SetTip(
                toAddLine,
                tooltipContent);
        }

        shapesCache.Add(toAddLine, (weakListener, currentPoints));
        AddToComparableShapesDictionary(comparable, toAddLine);

        ArrangeAction(previous, current, toAddLine);

        canvas.Children.Add(toAddLine);
    }

    protected void ArrangeEllipse(IGrouping<int, PointRangePair> point, double comparableAdjustedForSize, Action<double, Layoutable> ArrangeAction)
    {
        var toAddEllipse = new Ellipse()
        {
            Width = EllipseSize,
            Height = EllipseSize,
        };

        var weakListener = new WeakEventListener<Shape, object, PropertyChangedEventArgs>(toAddEllipse)
        {
            OnEventAction = (instance, sender, args) =>
            {
                UpdateFillForShape(instance);
            }
        };

        var points = point.Select(pair =>
        {
            pair.Point.PropertyChanged += weakListener.OnEvent;
            return pair.Point;
        }).ToList();

        var arrayBrush = (Brush)colorArrayToBrushConverter.Convert(points.Select(_point => _point.Foreground), typeof(Brush), null, CultureInfo.CurrentCulture);
        toAddEllipse.Fill = arrayBrush;

        if (TooltipTemplate?.Build(points) is StyledElement tooltipContent)
        {
            tooltipContent.DataContext = points;
            ToolTip.SetTip(
                toAddEllipse,
                tooltipContent);
        }

        shapesCache.Add(toAddEllipse, (weakListener, points));
        AddToComparableShapesDictionary(point.Key, toAddEllipse);

        ArrangeAction(comparableAdjustedForSize, toAddEllipse);

        canvas.Children.Add(toAddEllipse);
    }

    private void AddToComparableShapesDictionary(int key, Shape toAddShape)
    {
        if (!comparableShapesDictionary.TryGetValue(key, out var _))
        {
            comparableShapesDictionary.Add(key, []);
        }

        comparableShapesDictionary[key].Add(toAddShape);
    }

    protected void UpdateFillForShape(Shape instance)
    {
        //if (ToolTipService.GetToolTip(instance) is FrameworkElement element)
        //{
        //    element.DataContext = shapesCache[instance].Item2;
        //}

        instance.Fill = (Brush)colorArrayToBrushConverter.Convert(
            shapesCache[instance].Item2.Select(current => current.Foreground), typeof(Brush), null,
            CultureInfo.CurrentCulture)!;
    }

    private void ArrangeRectangleForHorizontal(double previousComparableAdjustedForSize, double comparableAdjustedForSize, Layoutable toAddLine)
    {
        toAddLine.Width = comparableAdjustedForSize - previousComparableAdjustedForSize;
        toAddLine.Height = EllipseSize * lineThicknessFactor;

        Canvas.SetLeft(toAddLine, previousComparableAdjustedForSize + (0.6 * EllipseSize));
        Canvas.SetTop(toAddLine, rectTop);
        toAddLine.ZIndex = 0;
    }

    private void ArrangeRectangleForVertical(double previousComparableAdjustedForSize, double comparableAdjustedForSize, Layoutable toAddLine)
    {
        toAddLine.Width = EllipseSize * lineThicknessFactor;
        toAddLine.Height = comparableAdjustedForSize - previousComparableAdjustedForSize;

        Canvas.SetLeft(toAddLine, rectTop);
        Canvas.SetTop(toAddLine, previousComparableAdjustedForSize + (0.6 * EllipseSize));
        toAddLine.ZIndex = 0;
    }

    private static void ArrangeEllipseHorizontal(double comparableAdjustedForSize, Layoutable toAddEllipse)
    {
        Canvas.SetLeft(toAddEllipse, comparableAdjustedForSize);
        Canvas.SetTop(toAddEllipse, 0);
        toAddEllipse.ZIndex = 1;
    }

    private static void ArrangeEllipseVertical(double comparableAdjustedForSize, Layoutable toAddEllipse)
    {
        Canvas.SetLeft(toAddEllipse, 0);
        Canvas.SetTop(toAddEllipse, comparableAdjustedForSize);
        toAddEllipse.ZIndex = 1;
    }

    private IValueConverter colorArrayToBrushConverter = new ColorArrayToHorizontalLinearBrushConverter();
}