using DailyTracker.Application.Todos.ViewModels.TodoSchedulerViewModel;
using DevExpress.WinUI.Scheduler;

namespace DailyTracker.Views;

public sealed partial class TodoTimelineScheduler : Grid
{
    public TodoTimelineScheduler()
    {
        InitializeComponent();

        scheduler.Views.Add(new WorkWeekView() { Caption = "Week View" });
        scheduler.Views.Add(new WeekView() { Caption = "Work Week View" });
        scheduler.Views.Add(new MonthView() { Caption = "Month View" });
        scheduler.Views.Add(new DayView()
        {
            Caption = "Day View",
            TimeRulers = new TimeRulerCollection()
            {
                new TimeRuler()
                {
                    AlwaysShowTimeDesignator = true,
                    ShowMinutes = true
                }
            }
        });
    }

    public IEnumerable<DateTimeRange> GetDateTimeRanges(DateTimeRangeCollection dateTimeRanges)
    {
        return dateTimeRanges?.Select(_ => new DateTimeRange(_.Start, _.End)) ?? new List<DateTimeRange>(0);
    }

    #region ViewModel
    public TodoSchedulerViewModel ViewModel
    {
        get => (TodoSchedulerViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoSchedulerViewModel), typeof(TodoTimelineScheduler), new PropertyMetadata(null));
    #endregion
}
