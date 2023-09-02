namespace DailyTracker.Application.ViewModels;

public sealed partial class TodoAuxillaryViewModel : GenericAuxillaryViewModel<TodoModel, TodoEntity>
{
    public override string ViewName { get; protected set; } = Resources.Todos;

    public TodoAuxillaryViewModel(ICommonServices commonServices, int unitChannelId = default)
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

    #region RefreshRecentTODO
    protected override Expression RecentDisplayExpression(ParameterExpression param)
    {
        return Expression.Call(
                typeof(string),
                nameof(string.Format),
                null,
                Expression.Constant("{0} \n {1}"),
                Expression.Property(param, nameof(TodoEntity.Todo)), 
                Expression.Call(
                    Expression.Property(param, nameof(TodoEntity.LastModified)),
                    nameof(ToString),
                    null,
                    Expression.Constant("(dd/MM/yy hh:mm tt)")));
    }
    #endregion

    #region RefreshRequired
    protected override Expression<Func<TodoEntity, bool>> IsRequiredExpression(ParameterExpression param)
    {
        return Expression.Lambda<Func<TodoEntity, bool>>(
            Expression.Property(param, nameof(TodoEntity.Required))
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
                Expression.Constant(@"{0} \n {1} \n {2} :: {3}"),
                Expression.NewArrayInit(
                    typeof(object),
                    Expression.Call(
                        Expression.Property(param, nameof(TodoEntity.DueDate)),
                        nameof(ToString),
                        null,
                        Expression.Constant("(dd/MM/yy hh:mm tt)")).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(TodoEntity.Category)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(TodoEntity.Todo)).ToReturnType(typeof(object)),
                    Expression.Property(param, nameof(TodoEntity.Id)).ToReturnType(typeof(object))));
    }
    #endregion

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await LoadAsync();
    }
}
