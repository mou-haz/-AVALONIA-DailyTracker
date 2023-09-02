namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericAuxillaryViewModel<TModel, TEntity>
{
    #region RefreshPreviousNode

    [RelayCommand]
    private void PreviousNodeValueTapped(NodeStringDecoy sender)
    {
        Messenger.Send(
            new UpdateEditableItemValueMessage(Messenger.Send<SelectedPropertyRequestMessage, int>(UnitChannelId), sender.Tag),
            UnitChannelId);
    }

    protected virtual MemberExpression GetSelectedPropertyExpression(string SelectedProperty, ParameterExpression param) 
        => Expression.Property(param, SelectedProperty);

    protected async virtual Task<Result> UpdatePreviousNode(string SelectedProperty,CancellationToken token)
    {
        try
        {
            ParameterExpression parameterExpression = Expression.Parameter(typeof(TEntity), "_model");
            ParameterExpression groupParameterExpression = Expression.Parameter(typeof(IGrouping<object, TEntity>), "_group");

            Expression<Func<IRelayCommand<NodeStringDecoy>>> _clickCommand = () => PreviousNodeValueTappedCommand;

            var groupCountExpression =
                Expression.Call(
                    null,
                    typeof(Enumerable)
                    .GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .First(_ => _.Name == nameof(Enumerable.Count) && _.GetParameters().Length == 1)
                    .MakeGenericMethod(typeof(TEntity)),
                    groupParameterExpression);

            var propertyValueExpression =
                GetSelectedPropertyExpression(SelectedProperty, parameterExpression)
                .GetMaxForProperty<TEntity>(groupParameterExpression)
                .ToReturnType(typeof(object));

            var nodeStringTextExpression =
                Expression.Call(
                    typeof(string),
                    nameof(string.Format),
                    null,
                    Expression.Constant("{0} :: {1}"),
                    propertyValueExpression,
                    groupCountExpression.ToReturnType(typeof(object)));

            var Previous = await _mediator.CreateStream(new GetGroupedEntitiesAsStreamQuery<TEntity,object,NodeStringDecoy>(
                    new GroupingRequestConfig<TEntity, object, NodeStringDecoy>(
                        GroupBy:
                        Expression.Lambda<Func<TEntity, object>>(
                            GetSelectedPropertyExpression(SelectedProperty, parameterExpression).ToReturnType(typeof(object)),
                            parameterExpression),
                        GroupResultOrderByDesc:
                        new List<Expression<Func<IGrouping<object, TEntity>, object>>>()
                        {
                            _ => _.Count()
                        },
                        GroupResultSelect:
                        Expression.Lambda<Func<IGrouping<object, TEntity>, NodeStringDecoy>>(
                            Expression.MemberInit(Expression.New(
                                typeof(NodeStringDecoy).GetConstructor(new[] { typeof(string), typeof(object), typeof(bool) }),

                                nodeStringTextExpression,
                                propertyValueExpression,
                                Expression.GreaterThan(groupCountExpression, Expression.Constant(0))),
                                Expression.Bind(
                                    typeof(NodeStringDecoy).GetProperty(nameof(NodeStringDecoy.ClickCommand)),
                                    _clickCommand.Body)),

                            groupParameterExpression))), token)
                .ToListAsync(token)
                .ConfigureAwait(false);

            await DispatcherService.InvokeAsync(() => PreviousNode.UpdateChildren(Previous));
            //await DispatcherService.InvokeAsync(PreviousNode.ClearChildren);

            //await foreach (var child in Previous)
            //{
            //    await DispatcherService.InvokeAsync(() => PreviousNode.AddChild(child));
            //}

            return Result.Ok(Resources.OperationSuccess, Resources.PreviousNode);
        }
        catch (OperationCanceledException)
        {
            return Result.Warning(Resources.UserCancelled, Resources.PreviousNode);
        }
        catch (Exception ex)
        {
            return Result.Error(Resources.FailedLoadAuxillaryPreviousNode, ex.GetExceptionDescription());
        }
    }

    private async Task<Result> LoadPreviousChildren(NodeStringDecoy previousNode, string SelectedProperty, CancellationToken token)
    {
        try
        {
            if (previousNode == null)
            {
                return Result.Error("Fatal Error","PreviousNode Value can't be null");
            }

            ParameterExpression parameterExpression = Expression.Parameter(typeof(TEntity), "_model");

            var nodeValue = previousNode.Tag;

            var Previous = _mediator.CreateStream(
                new GetEntitiesAsStreamQuery<TEntity,NodeStringDecoy>(
                    new SelectorRequestConfig<TEntity, NodeStringDecoy>(
                        Select:
                        _ => new NodeStringDecoy(_.Id.ToString(), _.Id, null) { ClickCommand = NodeIdTappedCommand },
                        Where:
                        Expression.Lambda<Func<TEntity, bool>>(
                            Expression.Equal(
                                GetSelectedPropertyExpression(SelectedProperty, parameterExpression).ToReturnType(typeof(object)),
                                Expression.Constant(nodeValue)),
                            parameterExpression)),true),
                cancellationToken:token);

            await foreach (var item in Previous)
            {
                await DispatcherService.InvokeAsync(() => PreviousNode.AddChild(item));
            }

            return Result.Ok(Resources.OperationSuccess, Resources.PreviousNode);
        }
        catch (OperationCanceledException)
        {
            return Result.Warning(Resources.UserCancelled, Resources.PreviousNode);
        }
        catch (Exception ex)
        {
            return Result.Error(Resources.FailedLoadAuxillaryPreviousNode, ex.GetExceptionDescription());
        }
    }

    protected async virtual Task<Result> RefreshPrevious(string SelectedProperty, CancellationToken cancellationToken)
    {
        if (PreviousNode == null)
        {
            return Result.Ok();
        }

        if (string.IsNullOrWhiteSpace(SelectedProperty))
        {
            PreviousNode.Text = $"{Resources.PreviousNode} :: (0)";
            return Result.Ok();
        }

        var parameterExpression = Expression.Parameter(typeof(TEntity), "_model");

        var count = await _mediator.Send(
            new GetCountQuery<TEntity, object>(
                await _mediator.Send(
                    new GetQueryableEntitiesAsQuery<TEntity, object>(
                        new SelectorRequestConfig<TEntity, object>(
                            Select:
                            Expression.Lambda<Func<TEntity, object>>(
                                GetSelectedPropertyExpression(SelectedProperty, parameterExpression).ToReturnType(typeof(object)),
                                parameterExpression)), true),
                    cancellationToken)),
            cancellationToken);

        await DispatcherService.InvokeAsync(() =>
        {
            PreviousNode.Text = $"{Resources.PreviousNode} :: ({count})";
            PreviousNode.HasUnrealizedChildren = count > 0;
        });

        return Result.Ok(Resources.OperationSuccess, Resources.PreviousNode);
    }
    #endregion
}