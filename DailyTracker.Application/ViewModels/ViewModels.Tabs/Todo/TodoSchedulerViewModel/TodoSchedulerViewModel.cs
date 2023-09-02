namespace DailyTracker.Application.ViewModels;
public sealed partial class TodoSchedulerViewModel : ViewModelBase
{
    public TodoSchedulerViewModel(ICommonServices commonServices)
        : base(commonServices) { }

    [ObservableProperty]
    ObservableCollection<Appointment> appointments = new();

    [ObservableProperty]
    private string title;

    [ObservableProperty]
    private IEnumerable<AppointmentLabel> labels;

    public DateTime Start => DateTime.Now.Subtract(new TimeSpan(7, 0, 0, 0));

    public async Task LoadAsync(IEnumerable<DateTimeRange> intervals, CancellationToken cancellationToken = default)
    {
        var labels = new List<string>();
        
        await DispatcherService.InvokeAsync(() => Appointments.Clear()).ConfigureAwait(false);

        foreach (var interval in intervals)
        {
            var appointmentStream = _mediator.CreateStream(
                new GetTotalAppointmentsStreamQuery(
                    new BaseRequestConfig<TodoEntity>(
                        Where: todo => (todo.StartDate > interval.Start && todo.StartDate < interval.End) ||
                        (todo.DoneDate > interval.Start && todo.DoneDate < interval.End))),
                cancellationToken);

            await foreach (var appointment in appointmentStream.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                if (!labels.Contains(appointment.Description))
                {
                    labels.Add(appointment.Description);
                }
                var newAppointment = appointment with
                {
                    LabelId = labels.IndexOf(appointment.Description)
                };

                await DispatcherService.InvokeAsync(() => Appointments.Add(newAppointment))
                    .ConfigureAwait(false);
            }
        }

        await DispatcherService.InvokeAsync(() =>
        {
            Title = Appointments.Count.ToString();

            Labels = labels.Select(label => new AppointmentLabel(labels.IndexOf(label), label));
        });
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task OnIntervalChanged(IEnumerable<DateTimeRange> intervals,CancellationToken cancellationToken = default)
    {
        await DecorateTask(LoadAsync(intervals,cancellationToken),
            "تحميل الجدول الزمني",
            IntervalChangedCancelCommand).ConfigureAwait(false);
    }
}
