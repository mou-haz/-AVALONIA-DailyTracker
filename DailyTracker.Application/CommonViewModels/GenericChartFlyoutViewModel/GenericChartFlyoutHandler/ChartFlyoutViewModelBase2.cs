using CommunityToolkit.Mvvm.DependencyInjection;

namespace DailyTracker.Application.ViewModels;

public partial class ChartFlyoutViewModelBase2 : ViewModelBase,INavigatedTo
{
    public ChartFlyoutViewModelBase2(ICommonServices commonServices)
            : base(commonServices) { }

    private Type EntityType { get; set; }

    private IChartFlyoutHandler ChartHandler { get; set; }

    public DomainEntityFilterBase ChartFilter => ChartHandler?.ChartFilter;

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

    partial void OnSelectedChartTypeChanged(ChartType value)
    {
        if (ChartSeries.SafeCount() <= 0)
        {
            return;
        }

        LoadResultCommand.TryExecute();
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
        EntityType
        .GetProperties()
        .Where(property => property.GetCustomAttribute<AggregatorAttribute>(false) != null)
        .ToList();

    protected AggregatorAttribute AggregatorAttribute => SortProperty.GetAttribute<AggregatorAttribute>(false);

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
        var _newSeriesCollection = SelectedChartType switch
        {
            ChartType.Column or ChartType.Line or ChartType.SPline or ChartType.Stacked or ChartType.Stacked100 =>
                await ChartHandler.GetSeriesCharts(
                        new SeriesChartRequestConfig(
                            ChartFilter.GetCurrentFilter(),
                            GroupProperty,
                            SortProperty,
                            XAxisProperty,
                            AggregatorAttribute.aggregateTypes,
                            SelectedChartType,
                            GetAdjustedForDisplayMemberExpress,
                            GetAdjustedForGroupingMemberExpress),
                        cancellationToken).ConfigureAwait(false),

            ChartType.Dounghut or ChartType.Pie =>
                    await ChartHandler.GetPieCharts(
                        new PieChartRequestConfig(
                            ChartFilter.GetCurrentFilter(),
                            GroupProperty,
                            SortProperty,
                            AggregatorAttribute.aggregateTypes,
                            GetAdjustedForDisplayMemberExpress,
                            GetAdjustedForGroupingMemberExpress),
                        SelectedChartType,
                        cancellationToken).ConfigureAwait(false),

            _ => throw new NotImplementedException()
        };

        await DispatcherService.InvokeAsync(() => ChartSeries = _newSeriesCollection)
                    .ConfigureAwait(false);
    }

    private bool CanLoadResult() => GroupProperty != null && SortProperty != null && (!IsCartesian || XAxisProperty != null);

    #region PrivateHelpers

    private string FormatObject(object toFormat)
    {
        if (toFormat is DateTime dateTime)
        {
            return dateTime.ToString(GetDisplayPercisionStringFormat);
        }
        else if (toFormat.GetType().IsNumericType())
        {
            if (Rounding > 0)
            {
                var numeric = Math.Floor(Convert.ToDouble(toFormat) / Math.Pow(10, Rounding));
                return $"{numeric * Math.Pow(10, Rounding)} : {(numeric + 1) * Math.Pow(10, Rounding)}";
            }
            else
            {
                return toFormat.ToString();
            }
        }
        else
        {
            return toFormat.ToString();
        }
    }

    private Expression GetAdjustedForGroupingMemberExpress(MemberExpression originalExpression)
    {
        var memberType = originalExpression.Member.GetUnderlyingType();
        if (memberType == typeof(DateTime))
        {
            var DatetimeSegmentMethod =
                typeof(Extensions)
                .GetMethod(nameof(Extensions.DbDatetimeSegmentFromFormat),
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
                new[] { memberType, typeof(string) });

            return Expression.Call(
                null,
                DatetimeSegmentMethod,
                originalExpression,
                Expression.Constant(DbDatetimeSegment, typeof(string)));
        }
        else if (memberType == typeof(DateTime?))
        {
            var DatetimeSegmentMethod =
                typeof(Extensions)
                .GetMethod(nameof(Extensions.NullableDbDatetimeSegmentFromFormat),
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
                new[] { memberType, typeof(string) });

            return Expression.Call(
                null,
                DatetimeSegmentMethod,
                originalExpression,
                Expression.Constant(DbDatetimeSegment, typeof(string)));
        }
        else if (memberType.IsNumericType())
        {
            return Expression.Divide(originalExpression, Expression.Constant(Math.Pow(10, Rounding), typeof(double))).ToReturnType(typeof(int));
        }
        else
        {
            return originalExpression;
        }
    }

    private Expression GetAdjustedForDisplayMemberExpress(Expression originalExpression, Type MemberType)
    {
        if (MemberType == typeof(DateTime))
        {
            return GetDateTimeExpressionForPercision(originalExpression);
        }
        else if (MemberType == typeof(DateTime?))
        {
            var nullableValueProperty = Expression.Property(originalExpression, nameof(Nullable<DateTime>.Value));

            return
                Expression.Condition(
                    Expression.Property(originalExpression, nameof(Nullable<DateTime>.HasValue)),
                    GetDateTimeExpressionForPercision(nullableValueProperty).ToReturnType<DateTime?>(),
                    originalExpression);
        }
        else if (Rounding > 0 && MemberType.IsNumericType())
        {
            var _rounding = Expression.Constant(Math.Pow(10, Rounding));
            var numericExpression =
                Expression.Multiply(
                    Expression.Call(
                        typeof(Math),
                        nameof(Math.Round),
                        null,
                        Expression.Divide(originalExpression.ToReturnType(typeof(double)), _rounding),
                        Expression.Constant(0, typeof(int))),
                    _rounding);

            return
                Expression.Call(
                typeof(string),
                nameof(string.Format),
                null,
                Expression.Constant("{0} : {1}"),
                numericExpression.ToReturnType(typeof(object)),
                Expression.Add(
                    numericExpression,
                    Expression.Constant(Math.Pow(10, Rounding))).ToReturnType(typeof(object)));
        }
        else
        {
            return Expression.Call(
                originalExpression,
                nameof(ToString),
                null);
        }
    }

    private NewExpression GetDateTimeExpressionForPercision(Expression originalExpression)
    {
        return Expression.New(
            typeof(DateTime).GetConstructor(BindingFlags.Public | BindingFlags.Instance, new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }),
            Expression.Property(originalExpression, nameof(DateTime.Year)),

            Percision > DateTimePercision.Month
            ? Expression.Constant(1)
            : Expression.Property(originalExpression, nameof(DateTime.Month)),

            Percision > DateTimePercision.Day
            ? Percision > DateTimePercision.Week
            ? Expression.Constant(1)
            : Expression.Property(originalExpression, nameof(DateTime.Day))
            : Expression.Property(originalExpression, nameof(DateTime.Day)),

            Percision > DateTimePercision.Hour
            ? Expression.Constant(1)
            : Expression.Property(originalExpression, nameof(DateTime.Hour)),

            Percision > DateTimePercision.Exact
            ? Expression.Constant(1)
            : Expression.Property(originalExpression, nameof(DateTime.Minute)),

            Expression.Constant(1));
    }


    private string DbDatetimeSegment => Percision switch
    {
        DateTimePercision.Exact => "%Y%m%d %H%M",
        DateTimePercision.Hour => "%Y%m%d %H",
        DateTimePercision.Day => "%Y%m%d",
        DateTimePercision.Week => "%Y%m%W",
        DateTimePercision.Month => "%Y%m",
        DateTimePercision.Year => "%Y",
        _ => "%Y%m%d %H%M"
    };

    private string GetDisplayPercisionStringFormat => Percision switch
    {
        DateTimePercision.Exact => "yy - MMM - ddd \n hh:mm t",
        DateTimePercision.Hour => "ddd - MMM - y \n HH",
        DateTimePercision.Week => "dd - MM - yy",
        DateTimePercision.Day => "ddd - MMM - yy",
        DateTimePercision.Month => "MMM yy",
        DateTimePercision.Year => "yyyy",
        _ => "yy - MMM - ddd \n hh:mm t"
    };

    #endregion

    public async Task OnNavigatedTo(object parameter)
    {
        await Task.Run(() =>
        {
            EntityType = parameter as Type;
            if (EntityType is null)
            {
                return;
            }

            var _chartHandlerType = typeof(ChartFlyoutHandler<>).MakeGenericType(EntityType);
            ChartHandler = Ioc.Default.GetService(_chartHandlerType) as IChartFlyoutHandler;
        }).ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => OnPropertyChanged(nameof(ChartFilter)))
            .ConfigureAwait(false);
    }
}