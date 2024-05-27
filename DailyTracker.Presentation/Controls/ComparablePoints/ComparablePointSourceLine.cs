using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using DailyTracker.Base.Application.UtilityRecords.DomainEntitiesHelperRecords.ComparablePoints;

namespace DailyTracker.Controls;

public sealed class ComparablePointSourceLine : TemplatedControl
{
    public int EllipseSize { get; } = 17;

    public ComparablePointSourceLine()
    {
        Loaded += OnControlLoaded;
    }

    #region ShowLabels
    public bool ShowLabels
    {
        get => GetValue(ShowLabelsProperty);
        set => SetValue(ShowLabelsProperty, value);
    }

    public static readonly StyledProperty<bool> ShowLabelsProperty =
        AvaloniaProperty.Register<ComparablePointSourceLine, bool>(
            nameof(ShowLabels));
    #endregion

    #region Orientation
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }
    
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<ComparablePointSourceLine, Orientation>(
            nameof(Orientation),
            defaultValue: Orientation.Horizontal);

    void OnOrientationChanged(ComparablePointSourceLine control)
    {
        control.UpdatePointRecords();
    }
    #endregion

    #region Points

    public Points Points
    {
        get => GetValue(PointsProperty);
        set => SetValue(PointsProperty, value);
    }

    public static readonly StyledProperty<Points> PointsProperty =
        AvaloniaProperty.Register<ComparablePointSourceLine, Points>(
            nameof(Points),
            defaultValue: null!);
    #endregion

    #region ComparablePointSource

    public IEnumerable<ComparableViewRecord> ComparablePointSource
    {
        get => GetValue(ComparablePointSourceProperty);
        set => SetValue(ComparablePointSourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable<ComparableViewRecord>> ComparablePointSourceProperty =
        AvaloniaProperty.Register<ComparablePointSourceLine, IEnumerable<ComparableViewRecord>>(
            nameof(ComparablePointSource),
            defaultValue: null!);
    
    private void OnComparablePointSourceChanged(ComparablePointSourceLine sourceLine)
    {
        sourceLine.UpdatePointRecords();
    }
    #endregion

    #region PointRecords
    public IEnumerable<PointRecord>? PointRecords
    {
        get => GetValue(PointRecordsProperty);
        set => SetValue(PointRecordsProperty, value);
    }

    public static readonly StyledProperty<IEnumerable<PointRecord>?> PointRecordsProperty =
        AvaloniaProperty.Register<ComparablePointSourceLine, IEnumerable<PointRecord>?>(
            nameof(PointRecords),
            defaultValue: null!);
    #endregion

    #region PointRecordsCount
    public int PointRecordsCount
    {
        get => GetValue(PointRecordsCountProperty);
        set => SetValue(PointRecordsCountProperty, value);
    }

    public static readonly StyledProperty<int> PointRecordsCountProperty =
        AvaloniaProperty.Register<ComparablePointSourceLine, int>(
            nameof(PointRecordsCount),
            defaultValue: 0);
    #endregion

    private void OnControlUnloaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnControlLoaded;
        Loaded += OnControlLoaded;

        Unloaded -= OnControlUnloaded;
        SizeChanged -= OnSizeChanged;
    }

    private void OnControlLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnControlLoaded;

        Unloaded += OnControlUnloaded;
        SizeChanged += OnSizeChanged;

        UpdatePointRecords();
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdatePointRecords();
    }

    private void UpdatePointRecords()
    {
        if (Orientation == Orientation.Horizontal)
        {
            UpdatePointRecordsForHorizontal();
        }
        else
        {
            UpdatePointRecordsForVertical();
        }

        void UpdatePointRecordsForHorizontal()
        {
            var _offset = (decimal)(Width / EllipseSize);

            var _groups = ComparablePointSource?.GroupBy(_ => (int)(_.ComparableValue * _offset));

            PointRecords =
                _groups?
                .Select(viewRecords => new PointRecord(
                (double)Math.Round(viewRecords.Select(_ => _.ComparableValue).Min(), 2),
                0,
                null,
                "",
                viewRecords.Select(_ => new ObjectDescriptionPairRecord(_.Description, _.Value))))
                .OrderBy(_ => _.X)
                .ToList();

            PointRecordsCount = PointRecords?.Count() ?? 0;

            UpdatePointsForHorizontal();
        }

        void UpdatePointRecordsForVertical()
        {
            var _offset = (decimal)(Height / EllipseSize);
            
            var _groups = ComparablePointSource?.GroupBy(_ => (int)(_.ComparableValue * _offset));

            PointRecords =
                _groups?
                .Select(viewRecords => new PointRecord(0,
                (double)Math.Round(viewRecords.Select(_ => _.ComparableValue).Min(), 2),
                null,
                "",
                viewRecords.Select(_ => new ObjectDescriptionPairRecord(_.Description, _.Value))))
                .OrderBy(_ => _.Y)
                .ToList();

            PointRecordsCount = PointRecords?.Count() ?? 0;

            UpdatePointsForVertical();
        }
    }

    private void UpdatePointsForHorizontal()
    {
        if (PointRecords is null)
        {
            return;
        }

        var _offset = Math.Max(0, Width);

        var tempPoints = new Points();

        foreach (var _point in PointRecords)
        {
            var point = new Point(_point.X * _offset, 0);
            tempPoints.Add(point);
        }

        Points = tempPoints;
    }

    private void UpdatePointsForVertical()
    {
        if (PointRecords is null)
        {
            return;
        }

        var _offset = Math.Max(0, Height);

        var tempPoints = new Points();

        foreach (var _point in PointRecords)
        {
            var point = new Point(0, _point.Y * _offset);
            tempPoints.Add(point);
        }

        Points = tempPoints;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == OrientationProperty)
        {
            OnOrientationChanged(this);
        }
        else if (change.Property == ComparablePointSourceProperty)
        {
            OnComparablePointSourceChanged(this);
        }
        else
        {
            base.OnPropertyChanged(change);
        }
    }
}