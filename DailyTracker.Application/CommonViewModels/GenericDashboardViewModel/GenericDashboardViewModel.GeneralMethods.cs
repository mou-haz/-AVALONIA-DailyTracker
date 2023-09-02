namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDashboardViewModel<TModel, TEntity> : ViewModelBase,
    INavigatedTo/*,
    INavigatedFrom*/
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    public abstract string DashboardViewName { get; }
    public GenericDashboardViewModel(ICommonServices _commonServices)
        : base(_commonServices)
    {
        PieChartPoints = new();
        LineChartSeries = new();
    }
    
    [ObservableProperty]
    private bool _isActive = false;
    
    [ObservableProperty]
    private ObservableCollection<DashboardLabelValue> _labels;

    [ObservableProperty]
    private ObservableCollection<ChartDataPoint> _pieChartPoints;

    [ObservableProperty]
    private bool _havePiePoints;

    protected async Task ClearPieChartPointsAsync()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            PieChartPoints.Clear();
            HavePiePoints = false;
        }).ConfigureAwait(false);
    }

    [ObservableProperty]
    private ObservableCollection<ChartLineSeries> _lineChartSeries = new();

    [ObservableProperty]
    private bool _haveLineChartSeries;

    protected async Task ClearLineChartSeriesAsync()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            LineChartSeries.Clear();
            HaveLineChartSeries = false;
        }).ConfigureAwait(false);
    }

    public async Task LoadDashboardAsync(CancellationToken cancellationToken = default)
    {
        Load();

        await Task.WhenAll(
             LoadDashboardLabels(cancellationToken),
             LoadDashboardPies(cancellationToken),
             LoadDashboardSeries(cancellationToken)).ConfigureAwait(false);

        //await LoadDashboardLabels(cancellationToken).ConfigureAwait(false);
        //await LoadDashboardPies(cancellationToken).ConfigureAwait(false);
        //await LoadDashboardSeries(cancellationToken).ConfigureAwait(false);
    }

    public async override void Unload()
    {
        await ClearLineChartSeriesAsync().ConfigureAwait(false);
        await ClearPieChartPointsAsync().ConfigureAwait(false);
        Labels = null;

        base.Unload();
    }

    protected abstract Task LoadDashboardPies(CancellationToken cancellationToken = default);

    protected abstract Task LoadDashboardSeries(CancellationToken cancellationToken = default);

    protected abstract Task LoadDashboardLabels(CancellationToken cancellationToken = default);

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await LoadDashboardAsync(token).ConfigureAwait(false);
        await base.OnRefresh(token).ConfigureAwait(false);
    }

    protected virtual Expression GetAdjustedForGroupingMemberExpress(MemberExpression originalExpression)
    {
        if (originalExpression.Member.GetUnderlyingType() == typeof(DateTime))
        {
            var DatetimeSegmentMethod =
                typeof(Extensions)
                .GetMethod(nameof(Extensions.DbDatetimeSegmentFromFormat),
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
                new[] { typeof(DateTime), typeof(string) });

            return Expression.Call(
                null,
                DatetimeSegmentMethod,
                originalExpression,
                Expression.Constant("%Y%m", typeof(string)));
        }
        else if (originalExpression.Member.GetUnderlyingType() == typeof(DateTime?))
        {
            var NullableDatetimeSegmentMethod =
                typeof(Extensions)
                .GetMethod(nameof(Extensions.NullableDbDatetimeSegmentFromFormat),
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
                new[] { typeof(DateTime?), typeof(string) });

            return Expression.Call(
                null,
                NullableDatetimeSegmentMethod,
                originalExpression,
                Expression.Constant("%Y%m", typeof(string)));
        }
        else
        {
            return originalExpression;
        }
    }

    protected virtual Expression GetAdjustedForDisplayMemberExpress(Expression originalExpression, Type MemberType)
    {
        if (MemberType == typeof(DateTime))
        {
            return Expression.New(
                        typeof(DateTime).GetConstructor(BindingFlags.Public | BindingFlags.Instance, new[] { typeof(int), typeof(int), typeof(int) }),
                        Expression.Property(originalExpression, nameof(DateTime.Year)),
                        Expression.Property(originalExpression, nameof(DateTime.Month)),
                        Expression.Constant(1));
        }
        else if (MemberType == typeof(DateTime?))
        {
            var nullableValueProperty = Expression.Property(originalExpression, nameof(Nullable<DateTime>.Value));

            return
                Expression.Condition(
                    Expression.Property(originalExpression,nameof(Nullable<DateTime>.HasValue)),
                    Expression.New(
                        typeof(DateTime).GetConstructor(BindingFlags.Public | BindingFlags.Instance, new[] { typeof(int), typeof(int), typeof(int) }),
                        Expression.Property(expression: nullableValueProperty, nameof(DateTime.Year)),
                        Expression.Property(expression: nullableValueProperty, nameof(DateTime.Month)),
                        Expression.Constant(1)).ToReturnType<DateTime?>(),
                    originalExpression);
        }
        //return 
        //    Expression.Call(
        //        nullableValueProperty,
        //        nameof(DateTime.AddDays),
        //        null,
        //        Expression.Subtract(
        //            Expression.Multiply(
        //                Expression.Property(nullableValueProperty,nameof(DateTime.Day)), 
        //                Expression.Constant(-1)),
        //            Expression.Constant(-1))
        //        .ToReturnType<double>());

        //    if (MemberType == typeof(DateTime))
        //{
        //    return originalExpression.ToReturnType<DateTime?>();
        //    //return Expression.Call(
        //    //    originalExpression,
        //    //    nameof(DateTime.ToString),
        //    //    null,
        //    //    Expression.Constant("MMMM yyyy", typeof(string)));
        //}
        //else if (MemberType == typeof(DateTime?))
        //{
        //    return originalExpression.ToReturnType<DateTime?>();
        //    //return Expression.Call(
        //    //    Expression.Property(originalExpression,nameof(Nullable<DateTime>.Value)),
        //    //    nameof(DateTime.ToString),
        //    //    null,
        //    //    Expression.Constant("MMMM yyyy", typeof(string)));
        //}

        return Expression.Call(
            originalExpression,
            nameof(ToString),
            null);
    }

    //public async Task OnNavigatedFrom()
    //{
    //    Unload();
    //}

    public async Task OnNavigatedTo(object parameter)
    {
        CancellationTokenSource cancellationTokenSource = new();

        await DecorateTask(
            RefreshCommand.TryExecuteAsync(cancellationTokenSource.Token),
            DashboardViewName,
            cancellationTokenSource.GetCancellationCommand()).ConfigureAwait(false);
    }
}