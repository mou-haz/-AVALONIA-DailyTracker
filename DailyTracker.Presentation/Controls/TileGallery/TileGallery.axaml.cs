// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.


using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Application.UtilityRecords.Navigation;

namespace DailyTracker.Controls;

public sealed partial class TileGallery : UserControl
{
    public TileGallery()
    {
        InitializeComponent();
    }

    public ICommand ItemClickCommand
    {
        get => GetValue(ItemClickCommandProperty);
        set => SetValue(ItemClickCommandProperty, value);
    }
    
    public static readonly StyledProperty<ICommand> ItemClickCommandProperty =
           AvaloniaProperty.Register<TileGallery,ICommand>(nameof(ItemClickCommand));

    public object ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }
    
    public static readonly StyledProperty<object> ItemsSourceProperty =
        AvaloniaProperty.Register<TileGallery,object>(nameof(ItemsSource));

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<TileGallery,Orientation>(nameof(Orientation));

    private void OnOrientationChanged(Orientation? newValue)
    {
        if (newValue is not { } orientation)
        {
            return;
        }

        if (orientation == Orientation.Vertical)
        {
            scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        }
        else
        {
            scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        CheckIfOrientationChanged(change.Property, change.NewValue as Orientation?);
        base.OnPropertyChanged(change);
    }

    private void CheckIfOrientationChanged(AvaloniaProperty property, Orientation? newValue)
    {
        if (property != OrientationProperty)
        {
            return;
        }
        
        OnOrientationChanged(newValue);
    }
    
    // private void OnItemInvoked(object sender, ItemsViewItemInvokedEventArgs args)
    // {
    //     if (args.InvokedItem is not NavigationItem item)
    //     {
    //         return;
    //     }
    //
    //     ItemClickCommand.TryExecute(item);
    // }
}