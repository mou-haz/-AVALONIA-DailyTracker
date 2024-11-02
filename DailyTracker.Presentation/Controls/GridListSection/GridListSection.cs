using System.Collections.Specialized;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels;

namespace DailyTracker.Controls;

public sealed class GridListSection : TemplatedControl
{
    public const string ListItemKey = "animationListContentGrid";

    #region ViewModel

    public ListViewModelBase ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<ListViewModelBase> ViewModelProperty =
        AvaloniaProperty.Register<DataGridListControl, ListViewModelBase>(nameof(ViewModel));

    #endregion

    #region ListItemElementName

    /// <summary>
    /// default value : itemPanel
    /// </summary>
    public string ListItemElementName
    {
        get => GetValue(ListItemElementNameProperty);
        set => SetValue(ListItemElementNameProperty, value);
    }

    public static readonly StyledProperty<string> ListItemElementNameProperty =
        AvaloniaProperty.Register<DataGridListControl, string>(nameof(ListItemElementName), "itemPanel");

    #endregion

    #region DataFetchSize

    public double DataFetchSize
    {
        get => (double)GetValue(DataFetchSizeProperty);
        set => SetValue(DataFetchSizeProperty, value);
    }

    public static readonly StyledProperty<double> DataFetchSizeProperty =
        AvaloniaProperty.Register<DataGridListControl, double>(nameof(DataFetchSize), 10d);

    #endregion

    #region DesiredWidth

    public double DesiredWidth
    {
        get => (double)GetValue(DesiredWidthProperty);
        set => SetValue(DesiredWidthProperty, value);
    }

    public static readonly StyledProperty<double> DesiredWidthProperty =
        AvaloniaProperty.Register<DataGridListControl, double>(nameof(DesiredWidth), 385d);

    #endregion

    #region IncrementalLoadingThreshold

    public double IncrementalLoadingThreshold
    {
        get => (double)GetValue(IncrementalLoadingThresholdProperty);
        set => SetValue(IncrementalLoadingThresholdProperty, value);
    }

    public static readonly StyledProperty<double> IncrementalLoadingThresholdProperty =
        AvaloniaProperty.Register<DataGridListControl, double>(nameof(IncrementalLoadingThreshold), 3d);

    #endregion

    #region ItemCornerRadius

    public CornerRadius ItemCornerRadius
    {
        get => GetValue(ItemCornerRadiusProperty);
        set => SetValue(ItemCornerRadiusProperty, value);
    }

    public static readonly StyledProperty<CornerRadius> ItemCornerRadiusProperty =
        AvaloniaProperty.Register<GridListSection, CornerRadius>(nameof(ItemCornerRadius),
            new CornerRadius(9));

    #endregion

    #region IsItemClickEnabled

    public bool IsItemClickEnabled
    {
        get => GetValue(IsItemClickEnabledProperty);
        set => SetValue(IsItemClickEnabledProperty, value);
    }

    public static readonly StyledProperty<bool> IsItemClickEnabledProperty =
        AvaloniaProperty.Register<DataGridListControl, bool>(nameof(IsItemClickEnabled), true);

    #endregion

    #region ItemTemplate

    public DataTemplate ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<DataTemplate> ItemTemplateProperty = AvaloniaProperty
        .Register<DataGridListControl, DataTemplate>(
            nameof(ItemTemplate));

    #endregion

    #region SelectionMode

    public SelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    public static readonly StyledProperty<SelectionMode> SelectionModeProperty = AvaloniaProperty
        .Register<DataGridListControl, SelectionMode>(
            nameof(SelectionMode));

    #endregion

    public static FuncMultiValueConverter<object, double> AdaptiveWidthConverter = new(
        args =>
        {
            var argArray = args.AsArray();
            double desiredWidth = argArray[0] as double? ?? 0;
            double containerWidth = argArray[1] as double? ?? 0;
            Thickness panelMargin = argArray[2] as Thickness? ?? new(0);
            int childrenCount = argArray[3] as int? ?? 0;

            containerWidth -= (panelMargin.Left + panelMargin.Right);
            if (containerWidth <= 0)
            {
                return 0;
            }
            
            var newWidth = CalculateItemWidth(childrenCount, containerWidth, desiredWidth);
            return Math.Floor(newWidth);
        });
    
    private static double CalculateItemWidth(int childrenCount, double containerWidth,
        double desiredWidth)
    {
        if (double.IsNaN(desiredWidth))
        {
            return desiredWidth;
        }

        var columns = CalculateColumns(containerWidth, desiredWidth);
        if (childrenCount > 0 && childrenCount < columns)
        {
            columns = childrenCount;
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
}