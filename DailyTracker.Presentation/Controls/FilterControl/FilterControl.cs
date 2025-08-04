using DailyTracker.Application.Common.Helpers;
using DailyTracker.Base.Application.Filtering;

namespace DailyTracker.Controls;

public sealed class FilterControl : TemplatedControl
{
    #region Filter

    public DomainEntityFilterBase Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    public static readonly StyledProperty<DomainEntityFilterBase> FilterProperty =
        AvaloniaProperty.Register<FilterControl, DomainEntityFilterBase>(nameof(Filter), null);

    #endregion

    #region SubmitFilterCommand

    public ICommand SubmitFilterCommand
    {
        get => GetValue(SubmitFilterCommandProperty);
        set => SetValue(SubmitFilterCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> SubmitFilterCommandProperty =
        AvaloniaProperty.Register<FilterControl, ICommand>(nameof(SubmitFilterCommand), null);

    #endregion
}