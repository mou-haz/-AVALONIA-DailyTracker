using DailyTracker.Application.Common.Helpers;
using DailyTracker.Base.Application.Filtering;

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
        AvaloniaProperty.Register<FilterInputSection, DomainEntityFilterBase>(nameof(Filter), null);

    #endregion
}