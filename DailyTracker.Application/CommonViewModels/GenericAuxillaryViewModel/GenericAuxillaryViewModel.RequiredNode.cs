namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericAuxillaryViewModel<TModel, TEntity>
{
    #region RefreshRequiredNode
    protected abstract Expression<Func<TEntity, bool>> IsRequiredExpression(ParameterExpression param);
    protected abstract Expression RequiredDisplayExpression(ParameterExpression param);
    protected async virtual Task<Result> RefreshRequired(CancellationToken token)
    {
        try
        {
            if (RequiredNode == null)
                return Result.Ok();

            var paramExpression = Expression.Parameter(typeof(TEntity));

            Expression<Func<IAsyncRelayCommand<NodeStringDecoy>>> _clickCommand = () => NodeIdTappedCommand;

            var Required = _mediator.CreateStream(
                new GetEntitiesAsStreamQuery<TEntity, NodeStringDecoy>(
                    new SelectorRequestConfig<TEntity, NodeStringDecoy>(
                        Select:
                        Expression.Lambda<Func<TEntity, NodeStringDecoy>>(
                        Expression.MemberInit(
                            Expression.New(
                                typeof(NodeStringDecoy).GetConstructor(new[] { typeof(string), typeof(object), typeof(IEnumerable<NodeStringDecoy>) }),
                                RecentDisplayExpression(paramExpression),
                                Expression.Property(paramExpression, nameof(IBaseEntity.Id)).ToReturnType(typeof(object)),
                                Expression.Constant(null, typeof(IEnumerable<NodeStringDecoy>))),
                            Expression.Bind(
                                typeof(NodeStringDecoy).GetProperty(nameof(NodeStringDecoy.ClickCommand)),
                                _clickCommand.Body)),
                        paramExpression),
                        Where:
                         IsRequiredExpression(paramExpression)), false),
                cancellationToken: token);

            await DispatcherService.InvokeAsync(async () => RequiredNode.Text = $"مطلوب :: ({await Required.CountAsync(token)})");

            await foreach (var item in Required)
            {
                await DispatcherService.InvokeAsync(() => RequiredNode.AddChild(item));
            }

            return Result.Ok(Resources.OperationSuccess, Resources.RequiredNode);
        }
        catch (OperationCanceledException)
        {
            return Result.Warning(Resources.UserCancelled, Resources.RequiredNode);
        }
        catch (Exception ex)
        {
            return Result.Error(Resources.FailedLoadAuxillaryRequiredNode, ex.GetExceptionDescription());
        }
    }
    #endregion
}