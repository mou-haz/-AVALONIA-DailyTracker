using System.Collections.Specialized;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Styling;

namespace DailyTracker.Controls;

// <summary>
// The AdaptiveGridView control allows to present information within a Grid View perfectly adjusting the
// total display available space. It reacts to changes in the layout as well as the content so it can adapt
// to different form factors automatically.
// </summary>
// <remarks>
// The number and the width of items are calculated based on the
// screen resolution in order to fully leverage the available screen space. The property ItemsHeight define
// the items fixed height and the property DesiredWidth sets the minimum width for the elements to add a
// new column.</remarks>
public partial class AdaptiveGridView : ListBox
{
    private bool _isLoaded;
    private ScrollBarVisibility _savedVerticalScrollBarVisibility;
    private ScrollBarVisibility _savedHorizontalScrollBarVisibility;
    private Orientation _savedOrientation;
    private bool _needToRestoreScrollStates;
    private bool _needContainerMarginForLayout;

    public AdaptiveGridView()
    {
        IsTabStop = false;
        SizeChanged += OnSizeChanged;
        //ItemsClick += OnItemClick;
        Items.CollectionChanged += ItemsOnVectorChanged;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

        UseLayoutRounding = false;
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        container.Tapped += OnItemClick;
        
        if (container is Layoutable element)
        {
            var heightBinding = new Binding()
            {
                Source = this,
                Path = "ItemHeight",
                Mode = BindingMode.TwoWay
            };

            var widthBinding = new Binding()
            {
                Source = this,
                Path = "ItemWidth",
                Mode = BindingMode.TwoWay
            };

            element.Bind(HeightProperty, heightBinding);
            element.Bind(WidthProperty, widthBinding);
        }

        if (container is ContentControl contentControl)
        {
            contentControl.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            contentControl.VerticalContentAlignment = VerticalAlignment.Stretch;
        }

        if (_needContainerMarginForLayout)
        {
            _needContainerMarginForLayout = false;
            RecalculateLayout(Bounds.Width);
        }
    }

    protected virtual double CalculateItemWidth(double containerWidth)
    {
        if (double.IsNaN(DesiredWidth))
        {
            return DesiredWidth;
        }

        var columns = CalculateColumns(containerWidth, DesiredWidth);

        if (Items != null && Items.Count > 0 && Items.Count < columns && StretchContentForSingleRow)
        {
            columns = Items.Count;
        }

        var fallbackThickness = default(Thickness);
        var itemMargin = AdaptiveHeightValueConverter.GetItemMargin(this, fallbackThickness);
        if (itemMargin.Equals(fallbackThickness))
        {
            _needContainerMarginForLayout = true;
        }

        return (containerWidth / columns) - itemMargin.Left - itemMargin.Right;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        OnOneRowModeEnabledChanged();
    }

    private void ItemsOnVectorChanged(object sender, NotifyCollectionChangedEventArgs @event)
    {
        if (!double.IsNaN(Bounds.Width))
        {
             RecalculateLayout(Bounds.Width);
        }
    }

    private void OnItemClick(object sender, TappedEventArgs e)
    {
        var cmd = ItemClickCommand;
        if (cmd == null || sender is not Control control)
        {
            return;
        }

        if (cmd.CanExecute(control.DataContext))
        {
            cmd.Execute(control.DataContext);
        }
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (HorizontalAlignment != HorizontalAlignment.Stretch)
        {
            var prevColumns = CalculateColumns(e.PreviousSize.Width, DesiredWidth);
            var newColumns = CalculateColumns(e.NewSize.Width, DesiredWidth);

            if (prevColumns != newColumns)
            {
                RecalculateLayout(e.NewSize.Width);
            }
        }
        else if (e.PreviousSize.Width != e.NewSize.Width)
        {
              RecalculateLayout(e.NewSize.Width);
        }
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _isLoaded = true;
        DetermineOneRowMode();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _isLoaded = false;
    }

    private void DetermineOneRowMode()
    {
        if (_isLoaded)
        {
            var itemsWrapGridPanel = ItemsPanelRoot as StackPanel;

            if (OneRowModeEnabled)
            {
                var b = new Binding()
                {
                    Source = this,
                    Path = "ItemHeight",
                    Converter = new AdaptiveHeightValueConverter(),
                    ConverterParameter = this
                };

                if (itemsWrapGridPanel != null)
                {
                    _savedOrientation = itemsWrapGridPanel.Orientation;
                    itemsWrapGridPanel.Orientation = Orientation.Vertical;
                }

                Bind(MaxHeightProperty, b);

                _savedHorizontalScrollBarVisibility = ScrollViewer.GetHorizontalScrollBarVisibility(this);
                _savedVerticalScrollBarVisibility = ScrollViewer.GetVerticalScrollBarVisibility(this);
                _needToRestoreScrollStates = true;

                ScrollViewer.SetVerticalScrollBarVisibility(this, ScrollBarVisibility.Hidden);
                ScrollViewer.SetHorizontalScrollBarVisibility(this, ScrollBarVisibility.Visible);
            }
            else
            {
                ClearValue(MaxHeightProperty);

                if (!_needToRestoreScrollStates)
                {
                    return;
                }

                _needToRestoreScrollStates = false;

                if (itemsWrapGridPanel != null)
                {
                    itemsWrapGridPanel.Orientation = _savedOrientation;
                }

                ScrollViewer.SetVerticalScrollBarVisibility(this, _savedVerticalScrollBarVisibility);
                ScrollViewer.SetHorizontalScrollBarVisibility(this, _savedHorizontalScrollBarVisibility);
            }
        }
    }

    private void RecalculateLayout(double containerWidth)
    {
        var itemsPanel = ItemsPanelRoot as Panel;
        var panelMargin = itemsPanel != null ?
                          itemsPanel.Margin.Left + itemsPanel.Margin.Right :
                          0;
        var padding = Padding.Left + Padding.Right;
        var border = BorderThickness.Left + BorderThickness.Right;

        containerWidth = containerWidth - padding - panelMargin - border;
        if (containerWidth > 0)
        {
            var newWidth = CalculateItemWidth(containerWidth);
            ItemWidth = Math.Floor(newWidth);
        }
    }
}

internal class AdaptiveHeightValueConverter : IValueConverter
{
    private Thickness thickness = new Thickness(0, 0, 4, 4);

    public Thickness DefaultItemMargin
    {
        get { return thickness; }
        set { thickness = value; }
    }

    public object Convert(object value, Type targetType, object parameter, CultureInfo cultureInfo)
    {
        if (value != null)
        {
            var gridView = (ListBox)parameter;
            if (gridView == null)
            {
                return value;
            }

            double.TryParse(value.ToString(), out double height);

            var padding = gridView.Padding;
            var margin = GetItemMargin(gridView, DefaultItemMargin);
            height = height + margin.Top + margin.Bottom + padding.Top + padding.Bottom;

            return height;
        }

        return double.NaN;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo cultureInfo)
    {
        throw new NotImplementedException();
    }

    internal static Thickness GetItemMargin(ListBox view, Thickness fallback = default(Thickness))
    {
        var setter = view.ItemContainerTheme?.Setters.OfType<Setter>()
            .FirstOrDefault(s => s.Property == Layoutable.MarginProperty);
        if (setter != null)
        {
            return (Thickness)setter.Value;
        }

        if (view.Items.Count <= 0)
        {
            return fallback;
        }

        if (view?.ContainerFromIndex(0) is Layoutable container)
        {
            return container.Margin;
        }

        // Use the default thickness for a GridViewItem
        return fallback;
    }
}