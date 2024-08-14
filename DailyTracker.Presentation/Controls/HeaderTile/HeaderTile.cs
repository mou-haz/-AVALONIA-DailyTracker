using Avalonia.Controls.Primitives;

namespace DailyTracker.Controls;

public sealed partial class HeaderTile : Button
{
    protected override Type StyleKeyOverride => typeof(HeaderTile);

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
}