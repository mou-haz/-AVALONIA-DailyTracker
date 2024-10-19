// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace DailyTracker.Controls;

public sealed partial class HeaderTile2 : UserControl
{
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty
        .Register<HeaderTile, string>(nameof(Title));

    public string Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public static readonly StyledProperty<string> DescriptionProperty = AvaloniaProperty
        .Register<HeaderTile, string>(nameof(Description));

    public object Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<object> SourceProperty = AvaloniaProperty
        .Register<HeaderTile, object>(nameof(Source));

    public HeaderTile2()
    {
        InitializeComponent();
    }
}