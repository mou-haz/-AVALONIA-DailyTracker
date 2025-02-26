namespace DailyTracker.Controls;

//TODO: need further refactoring
public class AdaptiveWrapPanel : WrapPanel
{
    private int columnsCount;

    #region DesiredItemWidth

    public static readonly StyledProperty<double> DesiredItemWidthProperty =
        AvaloniaProperty.Register<AdaptiveWrapPanel, double>(nameof(DesiredItemWidth),
            double.NaN);

    public double DesiredItemWidth
    {
        get { return GetValue(DesiredItemWidthProperty); }
        set { SetValue(DesiredItemWidthProperty, value); }
    }

    #endregion

    #region ItemMargin

    public static readonly StyledProperty<Thickness?> ItemMarginProperty =
        AvaloniaProperty.Register<AdaptiveWrapPanel, Thickness?>(nameof(ItemMargin));

    public Thickness? ItemMargin
    {
        get => GetValue(ItemMarginProperty);
        set => SetValue(ItemMarginProperty, value);
    }

    #endregion

    #region StretchContentForSingleRow

    public static readonly StyledProperty<bool> StretchContentForSingleRowProperty =
        AvaloniaProperty.Register<AdaptiveWrapPanel, bool>(nameof(StretchContentForSingleRow));

    public bool StretchContentForSingleRow
    {
        get { return GetValue(StretchContentForSingleRowProperty); }
        set { SetValue(StretchContentForSingleRowProperty, value); }
    }

    #endregion

    /// <summary>
    /// Initializes static members of the <see cref="AdaptiveWrapPanel"/> class.
    /// </summary>
    static AdaptiveWrapPanel()
    {
        AffectsMeasure<AdaptiveWrapPanel>(StretchContentForSingleRowProperty);
    }

    private Size previousSize = new(0, 0);

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size constraint)
    {
        CheckIfItemHeightNeedsRecalculation(constraint);
        previousSize = base.MeasureOverride(constraint);
        return previousSize;
    }

    /*
    private void CheckIfItemHeightNeedsRecalculation(Size constraint)
    {
        var desiredWidth = DesiredItemWidth;

        if (HorizontalAlignment != HorizontalAlignment.Stretch)
        {
            var prevColumns = CalculateColumns(previousSize.Width, desiredWidth);
            var newColumns = CalculateColumns(constraint.Width, desiredWidth);

            if (prevColumns != newColumns)
            {
                RecalculateLayout(Children, constraint.Width, desiredWidth, StretchContentForSingleRow);
            }
        }
        else if (!previousSize.Width.NumericsWithinFractionTolerance(constraint.Width))
        {
            RecalculateLayout(Children, constraint.Width, desiredWidth, StretchContentForSingleRow);
        }
    }
    */

    private void CheckIfItemHeightNeedsRecalculation(Size constraint)
    {
        var itemMargin = ItemMargin is null ? 0 : ItemMargin.Value.Left + ItemMargin.Value.Right;
        var desiredWidth = DesiredItemWidth + itemMargin;

        var childrenCount = Children.Count;
        var newColumns = CalculateColumns(childrenCount, constraint.Width, desiredWidth);

        var itemsBigger = ItemWidth * newColumns > constraint.Width;

        if (!previousSize.Width.NumericsWithinFractionTolerance(constraint.Width) || itemsBigger)
        {
            RecalculateLayout(
                newColumns,
                constraint.Width,
                desiredWidth);
        }
        else
        {
            if (newColumns == columnsCount)
            {
                return;
            }

            RecalculateLayout(
                newColumns,
                constraint.Width,
                desiredWidth);
        }

        columnsCount = newColumns;
        previousSize = constraint;
    }

    private void RecalculateLayout(int columns, double containerWidth,
        double desiredWidth)
    {
        var panelMargin = Margin.Left + Margin.Right;

        containerWidth -= panelMargin;
        if (containerWidth > 0)
        {
            var newWidth = CalculateItemWidth(columns, containerWidth, desiredWidth);
            ItemWidth = Math.Floor(newWidth);
        }
    }

    private static double CalculateItemWidth(int columns, double containerWidth,
        double desiredWidth)
    {
        if (double.IsNaN(desiredWidth))
        {
            return desiredWidth;
        }

        return (containerWidth / columns);
    }

    private static int CalculateColumns(int childrenCount, double containerWidth, double itemWidth)
    {
        var columns = (int)Math.Round(containerWidth / itemWidth);
        if (columns == 0)
        {
            columns = 1;
        }

        if (childrenCount > 0 && childrenCount < columns)
        {
            columns = childrenCount;
        }

        return columns;
    }
    /*
    private void RecalculateLayout(Avalonia.Controls.Controls? children, double containerWidth,
        double desiredWidth, bool stretchForSingleRow)
    {
        var panelMargin = Margin.Left + Margin.Right;

        containerWidth -= panelMargin;
        if (containerWidth > 0)
        {
            var newWidth = CalculateItemWidth(children, containerWidth, desiredWidth, stretchForSingleRow);
            ItemWidth = Math.Floor(newWidth);
        }
    }

    private static double CalculateItemWidth(Avalonia.Controls.Controls? children, double containerWidth,
        double desiredWidth, bool stretchForSingleRow)
    {
        if (double.IsNaN(desiredWidth))
        {
            return desiredWidth;
        }

        var columns = CalculateColumns(containerWidth, desiredWidth);
        if (children is { Count: > 0 } && children.Count < columns && stretchForSingleRow)
        {
            columns = children.Count;
        }

        return (containerWidth / columns);
    }

    private static int CalculateColumns(double containerWidth, double itemWidth)
    {
        var columns = (int)Math.Round(containerWidth / itemWidth);
        if (columns == 0)
        {
            columns = 1;
        }

        return columns;
    }*/
}