using Avalonia.Controls.Metadata;

namespace DailyTracker.Controls;

public delegate void ItemAddedEvent(object? sender, object? item);

[TemplatePart(Name = SortOptionsComboboxName, Type = typeof(ComboBox))]
[TemplatePart(Name = ProductsViewName, Type = typeof(ListBox))]
[TemplatePart(Name = SortToggleName, Type = typeof(ToggleButton))]
[TemplatePart(Name = AddButtonName, Type = typeof(Button))]
public partial class SubItemsContainerBase : TemplatedControl
{
    protected override Type StyleKeyOverride { get; } = typeof(SubItemsContainerBase);
    
    public event ItemAddedEvent ItemAdded;
    
    protected ComboBox? _sortOptions;
    private ListBox? _productsView;
    private ToggleButton? _sortToggle;

    private const string SortOptionsComboboxName = "SortOptionsCombobox";
    private const string ProductsViewName = "productsView";
    private const string SortToggleName = "SortToggle";
    private const string AddButtonName = "AddButton";
    
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        
        _sortOptions = e.NameScope.Find<ComboBox>(SortOptionsComboboxName);
        _sortToggle = e.NameScope.Find<ToggleButton>(SortToggleName);
        _productsView = e.NameScope.Find<ListBox>(ProductsViewName);

        if (IsLoaded)
        {
            OnLoaded(null!, null!);
        }
        else
        {
            Loaded += OnLoaded;
        }
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        _sortToggle?.IsCheckedChanged += OnSortToggled;
        
        _productsView?.KeyDown += ProcessItemsGridKeyDown;
        _productsView?.Items.CollectionChanged += OnItemsChanged;
        
        Loaded -= OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnUnloaded(object? sender, RoutedEventArgs e)
    {
        _sortToggle?.IsCheckedChanged -= OnSortToggled;
       
        _productsView?.KeyDown -= ProcessItemsGridKeyDown;
        _productsView?.Items.CollectionChanged -= OnItemsChanged;

        Loaded += OnLoaded;
        Unloaded -= OnUnloaded;
    }

    private void OnSortToggled(object? sender, RoutedEventArgs e)
    {
        IsSortDescending = _sortToggle?.IsChecked is true;
        OnSortOppositeDirection();
    }

    protected virtual void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs change)
    {
        if (change.Action is not NotifyCollectionChangedAction.Add)
        {
            return;
        }

        var item = _productsView?.Items[^1];
        ItemAdded?.Invoke(null, item);
        (_productsView?.Scroll as ScrollViewer)?.ScrollToEnd();
    }

    private void ProcessItemsGridKeyDown(object? sender, KeyEventArgs args)
    {
        if (args.Key is Key.Delete && sender is ListBox grid)
        {
            DeleteCommand.TryExecute(grid.SelectedItems);
        }
    }

    protected bool IsSortDescending = true;
    private void OnSortOppositeDirection()
    {
        var items = SubItems;
        for (var index = 1; index < items.Count; index++)
        {
            items.Move(index, 0);
        }
    }


    private static readonly GridLength MiniWidth = new GridLength(100);
    private static readonly GridLength NormalWidth = new GridLength(150);

    public static readonly FuncValueConverter<bool, GridLength> LayoutStateToWidthConverter =
        new FuncValueConverter<bool, GridLength>(isMini => isMini ? MiniWidth : NormalWidth);
}