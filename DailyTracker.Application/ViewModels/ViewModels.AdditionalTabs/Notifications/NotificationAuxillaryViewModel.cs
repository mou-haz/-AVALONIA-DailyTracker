namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationAuxillaryViewModel : GenericAuxillaryViewModel<NotificationModel, NotificationEntity>
{
    public override string ViewName { get; protected set; } = Resources.Notifications;

    public NotificationAuxillaryViewModel(ICommonServices commonServices, int unitChannelId = default)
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

    #region RefreshRecent
    protected override Expression RecentDisplayExpression(ParameterExpression param)
    {
        return Expression.Call(
                typeof(string),
                nameof(string.Format),
                null,
                Expression.Constant("{0} \n {1}"),
                Expression.Property(param, nameof(NotificationEntity.Title)),
                Expression.Call(
                    Expression.Property(param, nameof(NotificationEntity.LastModified)),
                    nameof(ToString),
                    null,
                    Expression.Constant("(dd/MM/yy hh:mm tt)")));
    }
    #endregion

    protected async override Task<Result> RefreshRequired(CancellationToken token)
    {
        return await Task.FromResult(Result.Ok())
            .ConfigureAwait(false);
    }

    protected override Expression<Func<NotificationEntity, bool>> IsRequiredExpression(ParameterExpression param)
    {
        throw new NotImplementedException();
    }

    protected override Expression RequiredDisplayExpression(ParameterExpression param)
    {
        throw new NotImplementedException();
    }
}