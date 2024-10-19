namespace DailyTracker;

public sealed class PathIconExtension : MarkupExtension
{
    public PathIconExtension(Geometry data) => Data = data;
    public PathIconExtension() { }

    public Color? Foreground { get; set; }
    public Geometry Data { get; set; }

    public override object ProvideValue(IServiceProvider provider)
    {
        PathIcon icon = new()
        {
            Data = Data
        };

        if (Foreground != null)
        {
            icon.Foreground = new SolidColorBrush()
            {
                Color = Foreground.Value
            };
        }

        return icon;
    }
}