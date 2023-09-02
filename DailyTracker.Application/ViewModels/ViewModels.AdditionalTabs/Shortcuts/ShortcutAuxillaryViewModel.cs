namespace DailyTracker.Application.ViewModels;

public sealed partial class ShortcutAuxillaryViewModel : GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity>
{
    public override string ViewName { get; protected set; } = Resources.Shortcuts;

    public ShortcutAuxillaryViewModel(ICommonServices commonServices,int unitChannelId = default)
        : base(commonServices,unitChannelId)
    {
    }

    public override void Load()
    {
        RecentNode = new NodeStringDecoy();
        PreviousNode = new NodeStringDecoy();
        SimilarNode = new NodeStringDecoy();

        base.Load();
    }

    #region RefreshRecentShortcut
    protected override Expression RecentDisplayExpression(ParameterExpression param)
    {
        return Expression.Call(
                typeof(string),
                nameof(string.Format),
                null,
                Expression.Constant("{0} \n {1}"),
                Expression.Property(param, nameof(ShortcutEntity.Name)),
                Expression.Call(
                    Expression.Property(param, nameof(ShortcutEntity.LastModified)),
                    nameof(ToString),
                    null,
                    Expression.Constant("(dd/MM/yy hh:mm tt)")).ToReturnType(typeof(object)));
    }
    #endregion

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await Task.CompletedTask;
    }

    protected async override Task<Result> RefreshRequired(CancellationToken token)
    {
        return await Task.FromResult(Result.Ok())
            .ConfigureAwait(false);
    }

    protected override Expression<Func<ShortcutEntity, bool>> IsRequiredExpression(ParameterExpression param)
    {
        throw new NotImplementedException();
    }

    protected override Expression RequiredDisplayExpression(ParameterExpression param)
    {
        throw new NotImplementedException();
    }
}
