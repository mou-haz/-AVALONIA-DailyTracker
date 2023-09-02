namespace DailyTracker.Application.ViewModels;

public partial class FinanceAuxillaryViewModel : GenericAuxillaryViewModel<FinanceModel, FinanceEntity>
{
    public override string ViewName { get; protected set; } = Resources.Finances;

    public FinanceAuxillaryViewModel(ICommonServices commonServices, int unitChannelId = default)
        : base(commonServices,unitChannelId)
    {
    }

    public override void Load()
    {
        RecentNode = new NodeStringDecoy();
        PreviousNode = new NodeStringDecoy();
        SimilarNode = new NodeStringDecoy();
        RequiredNode = new NodeStringDecoy();

        base.Load();
    }

    #region RefreshRecentFinance
    protected override Expression RecentDisplayExpression(ParameterExpression param)
    {
        MethodInfo method =
            typeof(string)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .First(_ => _.Name == nameof(string.Format) && _.GetParameters().Length == 2 && _.GetParameters()[1].GetCustomAttribute<ParamArrayAttribute>() != null);

        return Expression.Call(
                method,
                Expression.Constant(@"{0} \n {1}/{2} إلى {3} :: ({4}). \n {5}"),
                Expression.NewArrayInit(
                    typeof(object),
                    Expression.Call(
                        Expression.Property(param, nameof(FinanceEntity.LastModified)),
                        nameof(ToString),
                        null,
                        Expression.Constant("(dd/MM/yy hh:mm tt)")).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Paid)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Due)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Relatedentity)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Id)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Category)).ToReturnType(typeof(object))));
    }
    #endregion

    #region RefreshPreviousFinance
    protected override MemberExpression GetSelectedPropertyExpression(string SelectedProperty, ParameterExpression param)
    {
        if (SelectedProperty == nameof(FinanceEntity.WalletId))
            return Expression.Property(Expression.Property(param, nameof(FinanceEntity.Wallet)), nameof(WalletModel.Name));
        else
            return Expression.Property(param, SelectedProperty);
    }
    #endregion

    #region RefreshRequiredFinance
    protected override Expression<Func<FinanceEntity, bool>> IsRequiredExpression(ParameterExpression param)
    {
        return Expression.Lambda<Func<FinanceEntity, bool>>(
            Expression.Property(param, nameof(FinanceEntity.Required))
            , param);
    }

    protected override Expression RequiredDisplayExpression(ParameterExpression param)
    {
        MethodInfo method =
           typeof(string)
           .GetMethods(BindingFlags.Public | BindingFlags.Static)
           .First(_ => _.Name == nameof(string.Format) && _.GetParameters().Length == 2 && _.GetParameters()[1].GetCustomAttribute<ParamArrayAttribute>() != null);

        return Expression.Call(
                method,
                Expression.Constant(@"{0} \n {1} إلى {2} :: ({3}). \n {4}"),
                Expression.NewArrayInit(
                    typeof(object),
                    Expression.Call(
                        Expression.Property(param, nameof(FinanceEntity.DueDate)),
                        nameof(ToString),
                        null,
                        Expression.Constant("(dd/MM/yy hh:mm tt)")).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Due)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Relatedentity)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Id)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(FinanceEntity.Category)).ToReturnType(typeof(object))));
    }
    #endregion

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await LoadAsync();
    }
}
