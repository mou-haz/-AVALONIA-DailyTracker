using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace DailyTracker.Controls;

public sealed partial class TileGallery : TemplatedControl
{
    public ICommand ItemClickCommand
    {
        get => GetValue(ItemClickCommandProperty);
        set => SetValue(ItemClickCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> ItemClickCommandProperty =
        AvaloniaProperty.Register<TileGallery, ICommand>(nameof(ItemClickCommand));

    public IEnumerable ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable> ItemsSourceProperty =
        AvaloniaProperty.Register<TileGallery, IEnumerable>(nameof(ItemsSource));

    public IDataTemplate ItemsTemplate
    {
        get => GetValue(ItemsTemplateProperty);
        set => SetValue(ItemsTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> ItemsTemplateProperty =
        AvaloniaProperty.Register<TileGallery, IDataTemplate>(nameof(ItemsTemplate));

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<TileGallery, Orientation>(nameof(Orientation));
}