namespace DailyTracker.Application.ViewModels;

public sealed partial class NoteAuxillaryViewModel : GenericAuxillaryViewModel<NotesModel, NoteEntity>
{
    public override string ViewName { get; protected set; } = Resources.Notes;

    public NoteAuxillaryViewModel(ICommonServices commonServices, int unitChannelId = default)
        : base(commonServices, unitChannelId)
    {
    }

    public override void Load()
    {
        RecentNode = new NodeStringDecoy();
        PreviousNode = new NodeStringDecoy();

        base.Load();
    }

    #region RefreshRecentNote
    protected override Expression RecentDisplayExpression(ParameterExpression param)
    {
        return Expression.Call(
                typeof(string),
                nameof(string.Format),
                null,
                Expression.Constant("{0} \n {1}"),
                Expression.Property(param, nameof(NoteEntity.Title)),
                Expression.Call(
                    Expression.Property(param, nameof(NoteEntity.LastModified)),
                    nameof(ToString),
                    null,
                    Expression.Constant("(dd/MM/yy hh:mm tt)")));
    }
    
    #endregion

    protected async override Task<Result> RefreshRequired(CancellationToken token)
    {
        return await Task.FromResult(Result.Ok()).ConfigureAwait(false);
    }

    protected override Expression<Func<NoteEntity, bool>> IsRequiredExpression(ParameterExpression param)
    {
        throw new NotImplementedException();
    }

    protected override Expression RequiredDisplayExpression(ParameterExpression param)
    {
        throw new NotImplementedException();
    }
}