using DailyTracker.Base.Application.Utilities.DomainEntityFilter;

namespace DailyTracker.Controls;

public sealed class FilterInputSection : TemplatedControl
{
    #region Filter

    public DomainEntityFilterBase Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    public static readonly StyledProperty<DomainEntityFilterBase> FilterProperty =
        AvaloniaProperty.Register<FilterInputSection, DomainEntityFilterBase>(nameof(Filter), null);

    #endregion
}