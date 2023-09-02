using System.Linq.Expressions;
using DailyTracker.Base.Application.Services;

namespace DailyTracker.Base.Application.ViewModels;

public abstract partial class ChartFlyoutViewModelBase : ViewModelBase
{
    public ChartFlyoutViewModelBase(
        ICommonServices commonServices,
        Type modelType)
            : base(commonServices) => ModelType = modelType;

    protected readonly Type ModelType;

    public abstract DomainEntityFilterBase ChartFilter { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSelectPercision))]
    [NotifyPropertyChangedFor(nameof(CanSelectRounding))]
    [NotifyPropertyChangedFor(nameof(SortProperties))]
    [NotifyCanExecuteChangedFor(nameof(LoadResultCommand))]
    private PropertyInfo groupProperty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadResultCommand))]
    private PropertyInfo sortProperty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSelectPercision))]
    [NotifyPropertyChangedFor(nameof(CanSelectRounding))]
    [NotifyCanExecuteChangedFor(nameof(LoadResultCommand))]
    private PropertyInfo xAxisProperty;

    [ObservableProperty]
    private DateTimePercision percision = DateTimePercision.Month;

    [ObservableProperty]
    private int rounding = 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCartesian))]
    [NotifyPropertyChangedFor(nameof(IsPie))]
    [NotifyCanExecuteChangedFor(nameof(LoadResultCommand))]
    private ChartType selectedChartType;

    async partial void OnSelectedChartTypeChanged(ChartType value)
    {
        if (ChartSeries.SafeCount() <= 0)
        {
            return;
        }

        await LoadResultCommand.TryExecuteAsync().ConfigureAwait(false);
    }

    [ObservableProperty]
    private ObservableCollection<ChartLineSeries> chartSeries = new();

    public bool IsCartesian => SelectedChartType == ChartType.Column || SelectedChartType == ChartType.Line || SelectedChartType == ChartType.SPline || SelectedChartType == ChartType.Stacked || SelectedChartType == ChartType.Stacked100;
    public bool IsPie => SelectedChartType == ChartType.Pie || SelectedChartType == ChartType.Dounghut;

    public bool CanSelectPercision =>
        (GroupProperty?.PropertyType.IsAssignableFrom(typeof(DateTime)) ?? false)
        || (XAxisProperty?.PropertyType.IsAssignableFrom(typeof(DateTime)) ?? false);

    public bool CanSelectRounding =>
        (GroupProperty?.PropertyType.IsNumericType() ?? false)
        || (XAxisProperty?.PropertyType.IsNumericType() ?? false);

    public IEnumerable<PropertyInfo> SortProperties =>
        ModelProperties
        .Where(_ =>
        _ == GroupProperty ||
        _.GetCustomAttribute<AggregatorAttribute>(true).aggregateTypes == AggregateTypes.Sum);

    //sortProps => ModelProps where there can sum or current group
    public IReadOnlyList<PropertyInfo> ModelProperties =>
        ModelType
        .GetProperties()
        .Where(property => property.GetCustomAttribute<AggregatorAttribute>(false) != null)
        .ToList();

    protected AggregatorAttribute AggregatorAttribute => ModelType.GetProperty(SortProperty.Name).GetAttribute<AggregatorAttribute>(false);

    [RelayCommand(IncludeCancelCommand = true, CanExecute = nameof(CanLoadResult))]
    protected async virtual Task OnLoadResult(CancellationToken cancellationToken)
    {
        await DecorateTask(
            ExecuteLoadingChartResult(cancellationToken),
            "تحميل الرسم البياني",
            LoadResultCancelCommand).ConfigureAwait(false);
    }

    private async Task ExecuteLoadingChartResult(CancellationToken cancellationToken)
    {
        var newChartSeriesCollection = SelectedChartType switch
        {
            ChartType.Column or ChartType.Line or ChartType.SPline or ChartType.Stacked or ChartType.Stacked100 =>
            await GetCartesianChartSeries(cancellationToken).ConfigureAwait(false),

            ChartType.Dounghut or ChartType.Pie =>
            await GetPieChartSeries(cancellationToken).ConfigureAwait(false),

            _ => throw new NotImplementedException()
        };

        await DispatcherService.InvokeAsync(() =>
        {
            ChartSeries = newChartSeriesCollection;
        }).ConfigureAwait(false);
    }

    private bool CanLoadResult() => GroupProperty != null && SortProperty != null && (!IsCartesian || XAxisProperty != null);

    protected abstract Task<ObservableCollection<ChartLineSeries>> GetPieChartSeries(CancellationToken cancellationToken = default);

    protected abstract Task<ObservableCollection<ChartLineSeries>> GetCartesianChartSeries(CancellationToken cancellationToken = default);
}