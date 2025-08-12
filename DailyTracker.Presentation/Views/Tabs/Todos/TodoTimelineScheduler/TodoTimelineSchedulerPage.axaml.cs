using DailyTracker.MVVM.Todos.ViewModels.Scheduler;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class TodoTimelineSchedulerPage : UserControl, IPageWithViewModel<TodoSchedulerViewModel>
{
    public TodoTimelineSchedulerPage()
    {
        InitializeComponent();
    }

    /*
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
    */

    // public IEnumerable<DateTimeRange> GetDateTimeRanges(DateTimeRangeCollection dateTimeRanges)
    // {
    //     return dateTimeRanges?.Select(_ => new DateTimeRange(_.Start, _.End)) ?? new List<DateTimeRange>(0);
    // }

    public Task SetViewModelImpl(TodoSchedulerViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public TodoSchedulerViewModel PageViewModelImpl => DataContext as TodoSchedulerViewModel;
}