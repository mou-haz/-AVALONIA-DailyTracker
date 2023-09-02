using System.Drawing;

namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDashboardViewModel<TModel, TEntity>
{
    protected async Task<DashboardLabelValue> GetDashboardCountLabel(
        string label,
        Expression<Func<TEntity, bool>> where,
        Func<double, string> ValueToDisplayConverter,
        PropertyInfo dateTimeCompareProperty,
        CancellationToken cancellationToken = default)
    {
        var MonthStartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
        var MonthEndDate = MonthStartDate.AddMonths(1);

        double Total = await _mediator.Send(new GetEntitiesCountQuery<TEntity>(
            new BaseRequestConfig<TEntity>(Where: where)),
            cancellationToken).ConfigureAwait(false);

        var paramExpression = Expression.Parameter(typeof(TEntity));
        var datetimePropertyExpression = Expression.Property(paramExpression, dateTimeCompareProperty);

        var Average = await _mediator.Send(
           new GetAverageQueryByGroupingRequest<TEntity,object>(
               new GroupingRequestConfig<TEntity, object, double>(
                   GroupBy:
                   Expression.Lambda<Func<TEntity, object>>(
                       GetAdjustedForGroupingMemberExpress(datetimePropertyExpression),
                       paramExpression),
                   GroupResultSelect: _ => _.Count(),
                   Where: where)),
           cancellationToken).ConfigureAwait(false);

        var ThisMonthCount = await _mediator.Send(
            new GetEntitiesCountQuery<TEntity>(
                new BaseRequestConfig<TEntity>(
                    Where:
                    Expression.Lambda<Func<TEntity, bool>>(
                        Expression.And(
                            Expression.GreaterThanOrEqual(datetimePropertyExpression.ToReturnType(typeof(DateTime?)), Expression.Constant(MonthStartDate, typeof(DateTime?))),
                            Expression.LessThan(datetimePropertyExpression.ToReturnType(typeof(DateTime?)), Expression.Constant(MonthEndDate, typeof(DateTime?)))),
                        paramExpression)
                    .AndAlso(where))),
            cancellationToken).ConfigureAwait(false);

        return await CommonDashboardLabel(label, ValueToDisplayConverter, Total, Average, ThisMonthCount).ConfigureAwait(false);
    }

    protected async Task<DashboardLabelValue> GetDashboardSumLabel(
        string label,
        Expression<Func<TEntity, bool>> where,
        PropertyInfo propToSelect,
        Func<double, string> ValueToDisplayConverter,
        PropertyInfo dateTimeCompareProperty,
        CancellationToken cancellationToken = default)
    {
        var MonthStartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var MonthEndDate = MonthStartDate.AddMonths(1);

        var paramExpression = Expression.Parameter(typeof(TEntity));
        var datetimePropertyExpression = Expression.Property(paramExpression, dateTimeCompareProperty);
        var groupParamExpression = Expression.Parameter(typeof(IGrouping<object, TEntity>));
        
        var Total = await _mediator.Send(
            new GetSumQueryBySelectorRequest<TEntity>(
                new SelectorRequestConfig<TEntity, double>(
                    Select:
                    Expression.Lambda<Func<TEntity, double>>(
                        Expression.Property(paramExpression, propToSelect).ToReturnType(typeof(double)),
                        paramExpression),
                    Where: where)),
            cancellationToken).ConfigureAwait(false);

        var Average = await _mediator.Send(
            new GetAverageQueryByGroupingRequest<TEntity,object>(
                new GroupingRequestConfig<TEntity, object, double>(
                    GroupBy:
                    Expression.Lambda<Func<TEntity, object>>(
                        GetAdjustedForGroupingMemberExpress(datetimePropertyExpression),
                        paramExpression),

                    GroupResultSelect:
                    Expression.Lambda<Func<IGrouping<object, TEntity>, double>>(
                        groupParamExpression.GetSumForList(
                            Expression.Lambda<Func<TEntity, double>>(
                                Expression.Property(paramExpression, propToSelect),
                                paramExpression)).ToReturnType(typeof(double)),
                        groupParamExpression),

                    Where: where)),
            cancellationToken).ConfigureAwait(false);

        var ThisMonth = await _mediator.Send(
           new GetSumQueryBySelectorRequest<TEntity>(
               new SelectorRequestConfig<TEntity, double>(
                   Select:
                   Expression.Lambda<Func<TEntity, double>>(
                       Expression.Property(paramExpression, propToSelect).ToReturnType(typeof(double)),
                       paramExpression),
                   Where:
                   Expression.Lambda<Func<TEntity, bool>>(
                       Expression.And(
                           Expression.GreaterThanOrEqual(datetimePropertyExpression.ToReturnType(typeof(DateTime?)), Expression.Constant(MonthStartDate, typeof(DateTime?))),
                           Expression.LessThan(datetimePropertyExpression.ToReturnType(typeof(DateTime?)), Expression.Constant(MonthEndDate, typeof(DateTime?)))),
                       paramExpression).AndAlso(where))),
           cancellationToken).ConfigureAwait(false);

        return await CommonDashboardLabel(label, ValueToDisplayConverter, Total, Average, ThisMonth).ConfigureAwait(false);
    }

    protected async Task<DashboardLabelValue> CommonDashboardLabel(
        string label,
        Func<double, string> ValueToDisplayConverter,
        double Total,
        double Average,
        double ThisMonth)
    {
        var Change = Average != 0 ? ThisMonth / Average - 1 : 0;

        return await DispatcherService.InvokeAsync(() =>
        {
            (var SecValueBrush, var SecValueText) = Change switch
            {
                > 0 => (Color.Green.ToArgb(), $"{Resources.increaseChar}  {Math.Abs(Change).ToString("P")} عن المتوسط"),
                < 0 => (Color.Red.ToArgb(), $"{Resources.decreaseChar}  {Math.Abs(Change).ToString("P")} عن المتوسط"),
                _ => (Color.AntiqueWhite.ToArgb(), $"{Resources.stableChar} لا تغير عن المتوسط")
            };

            return new DashboardLabelValue(
                label,
                Value: ValueToDisplayConverter(Total),
                Nodes: new ObservableCollection<DashboardLabelValue>()
                {
                    new DashboardLabelValue(
                        Resources.MonthLabel,
                        Value: ValueToDisplayConverter(ThisMonth),
                        SecValue : SecValueText,
                        SecValueBrush : SecValueBrush)
                });
        }).ConfigureAwait(false);
    }
}