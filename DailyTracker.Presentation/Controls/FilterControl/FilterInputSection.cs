namespace DailyTracker.Controls;

public class FilterInputSection : TemplatedControl
{
    #region Filter

    public DomainEntityFilterBase Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    public static readonly StyledProperty<DomainEntityFilterBase> FilterProperty =
        AvaloniaProperty.Register<FilterInputSection, DomainEntityFilterBase>(nameof(Filter));

    #endregion
    
    #region Orientation

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<FilterInputSection, Orientation>(nameof(Orientation));

    #endregion
}