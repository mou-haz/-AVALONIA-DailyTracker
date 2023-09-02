namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericAuxillaryViewModel<TModel, TEntity>
{
    #region RefreshRecentNode
    protected abstract Expression RecentDisplayExpression(ParameterExpression param);
    protected async virtual Task<Result> RefreshRecent(CancellationToken token)
    {
        try
        {
            if (RecentNode == null)
                return Result.Ok();

            var parameterExpression = Expression.Parameter(typeof(TEntity));

            Expression<Func<IAsyncRelayCommand<NodeStringDecoy>>> _clickCommand = () => NodeIdTappedCommand;

            var Recents = _mediator.CreateStream(
                new GetEntitiesAsStreamQuery<TEntity, NodeStringDecoy>(
                    new SelectorRequestConfig<TEntity, NodeStringDecoy>(
                        Select:
                        Expression.Lambda<Func<TEntity, NodeStringDecoy>>(
                        Expression.MemberInit(
                            Expression.New(
                                typeof(NodeStringDecoy).GetConstructor(new[] { typeof(string), typeof(object), typeof(IEnumerable<NodeStringDecoy>) }),
                                RecentDisplayExpression(parameterExpression),
                                Expression.Property(parameterExpression, nameof(IBaseEntity.Id)).ToReturnType(typeof(object)),
                                Expression.Constant(null, typeof(IEnumerable<NodeStringDecoy>))),
                            Expression.Bind(
                                typeof(NodeStringDecoy).GetProperty(nameof(NodeStringDecoy.ClickCommand)),
                                _clickCommand.Body)),
                        parameterExpression),
                        OrderByDesc:
                        new List<Expression<Func<TEntity, object>>>() { _ => _.LastModified },
                        Take: RecentCount), false),
                cancellationToken: token);

            await DispatcherService.InvokeAsync(async () => RecentNode.Text = $"{Resources.RecentlyAdded} :: ({await Recents.CountAsync(token)})");

            await foreach (var item in Recents)
            {
                await DispatcherService.InvokeAsync(() => RecentNode.AddChild(item));
            }

            return Result.Ok(Resources.OperationSuccess, Resources.RecentlyAdded);
        }
        catch (OperationCanceledException)
        {
            return Result.Warning(Resources.UserCancelled, Resources.RecentlyAdded);
        }
        catch (Exception ex)
        {
            return Result.Error(Resources.FailedLoadAuxillaryRecentNode, ex.GetExceptionDescription());
        }
    }
    #endregion
}