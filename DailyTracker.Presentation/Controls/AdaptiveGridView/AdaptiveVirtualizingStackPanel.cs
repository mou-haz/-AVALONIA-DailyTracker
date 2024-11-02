/*using Avalonia.Layout;

namespace DailyTracker.Controls;

public class AdaptiveVirtualizingStackPanel : VirtualizingStackPanel
{
    #region DesiredItemWidth

    public static readonly StyledProperty<double> DesiredItemWidthProperty =
        AvaloniaProperty.Register<AdaptiveVirtualizingStackPanel, double>(nameof(DesiredItemWidth),
            double.NaN);

    public double DesiredItemWidth
    {
        get { return GetValue(DesiredItemWidthProperty); }
        set { SetValue(DesiredItemWidthProperty, value); }
    }
    #endregion

    #region StretchContentForSingleRow
    public static readonly StyledProperty<bool> StretchContentForSingleRowProperty =
        AvaloniaProperty.Register<AdaptiveVirtualizingStackPanel, bool>(nameof(StretchContentForSingleRow));

    public bool StretchContentForSingleRow
    {
        get { return GetValue(StretchContentForSingleRowProperty); }
        set { SetValue(StretchContentForSingleRowProperty, value); }
    }
    #endregion

    /// <summary>
    /// Initializes static members of the <see cref="AdaptiveVirtualizingStackPanel"/> class.
    /// </summary>
    static AdaptiveVirtualizingStackPanel()
    {
        AffectsMeasure<AdaptiveVirtualizingStackPanel>(StretchContentForSingleRowProperty);
    }

    private Size previousSize = new(0, 0);

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size constraint)
    {
        CheckIfItemHeightNeedsRecalculation(constraint);
        previousSize = base.MeasureOverride(constraint);
        return previousSize;
    }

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
    }
}*/