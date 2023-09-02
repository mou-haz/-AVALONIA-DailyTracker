namespace DailyTracker.Application.ViewModels;

public sealed partial class NotesDashboardViewModel : GenericDashboardViewModel<NotesModel,NoteEntity>
{
    public override string DashboardViewName => "لوحة المعلومات الخاصة بالملاحظات";
    
    public NotesDashboardViewModel(ICommonServices _commonServices)
        : base(_commonServices)
    {
    }

    protected override Task LoadDashboardPies(CancellationToken cancellationToken =default)
    {
        return Task.CompletedTask;
    }

    protected async override Task LoadDashboardSeries(CancellationToken cancellationToken = default)
    {
        var _series = _mediator.CreateStream(
            new GetEntitiesAsStreamQuery<NoteEntity, ChartLineSeries>(
                new SelectorRequestConfig<NoteEntity, ChartLineSeries>(
                    Select:
                    _ => new ChartLineSeries(_.Title, _
                        .Notepoints
                        .Select(notepoint => new ChartDataPoint(
                            notepoint.Datetime,
                            notepoint.Value))
                        .AsObservableCollection(),
                        ChartType.SPline),

                    Where: _ => _.Notepoints.Count > 0,
                    AdditionalConfig: new NoteAdditionalConfig(IncludeNotepoints: true)),
                false),
            cancellationToken);

        await ClearLineChartSeriesAsync().ConfigureAwait(false);

        await foreach (var _item in _series.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            await DispatcherService.InvokeAsync(() =>
            {
                LineChartSeries.Add(_item);
                if (!HaveLineChartSeries)
                {
                    HaveLineChartSeries = true;
                }
            }).ConfigureAwait(false);
        }
    }

    protected override Task LoadDashboardLabels(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
