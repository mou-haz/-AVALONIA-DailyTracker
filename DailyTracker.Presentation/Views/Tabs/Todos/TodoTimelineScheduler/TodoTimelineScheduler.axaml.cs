using DailyTracker.Base.Application.Appointments;
using DailyTracker.Base.Domain.Common.Collections.Observable;
using DailyTracker.MVVM.Todos.ViewModels.Scheduler;

namespace DailyTracker.Views;

public sealed partial class TodoTimelineScheduler : Border
{
    public TodoTimelineScheduler()
    {
        InitializeComponent();

        // scheduler.Views.Add(workWeekView);
        // scheduler.Views.Add(weekView);
        // scheduler.Views.Add(monthView);
        // scheduler.Views.Add(dayView);
        //scheduler.PropertyChanged += OnViewDatesChanged;
    }

    /*
    private async void OnViewDatesChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != CalendarView.ViewDateProperty)
        {
            return;
        }

        var start = scheduler.ViewDate.DateWeekStart();
        
        IEnumerable<DateTimeRange> ranges = [new(start, start.AddDays(7))];
        PageViewModelImpl.RefreshOperation.OperationInformation.UpdateIntervals(ranges);
        await PageViewModelImpl.RefreshOperation.ExecuteAsync(CancellationToken.None).ConfigureAwait(false);
    }
    */

    /*
    private static readonly DayView dayView = new()
    {
        Caption = SharedUI.Strings.Resources.DayView,
        TimeRulers =
        [
            new TimeRuler
            {
                AlwaysShowTimeDesignator = true,
                ShowMinutes = true
            }
        ]
    };

    private static readonly MonthView monthView = new() { Caption = SharedUI.Strings.Resources.MonthView };
    private static readonly WeekView weekView = new() { Caption = SharedUI.Strings.Resources.WeekView };
    private static readonly WorkWeekView workWeekView = new() { Caption = SharedUI.Strings.Resources.WorkWeekView };

    public IEnumerable<DateTimeRange> GetDateTimeRanges(DateTimeRangeCollection dateTimeRanges)
    {
        return dateTimeRanges?.Select(_ => new DateTimeRange(_.Start, _.End)) ?? new List<DateTimeRange>(0);
    }
    */

    public TodoSchedulerViewModel PageViewModelImpl => DataContext as TodoSchedulerViewModel;

    public static readonly
        FuncValueConverter<ObservableRangedCollection<Appointment>, ObservableRangedCollection<CalendarEvent>>
        AppointmentToEventConverter =
            new(apps => apps.ToMappingCollection(app => new CalendarEvent
                {
                    Title = app.Subject,
                    Start = app.Start,
                    End = app.End
                }));
}