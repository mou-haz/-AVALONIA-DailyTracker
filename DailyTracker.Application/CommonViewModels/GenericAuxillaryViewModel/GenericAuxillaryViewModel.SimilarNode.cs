namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericAuxillaryViewModel<TModel, TEntity>
{
    #region RefreshSimilarNode

    [RelayCommand]
    private void SimilarNodeValueTapped(NodeStringDecoy sender)
    {
        var nodeRecord = sender.Tag as SimilarValueNodeRecord;
        Messenger.Send(new UpdateEditableItemValueMessage(nodeRecord.propertyName, nodeRecord.value), UnitChannelId);
    }

    protected virtual IEnumerable<PropertyInfo> SimilarMemberExpressions =>
        typeof(TEntity)
        .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase | BindingFlags.FlattenHierarchy)
        .Where(_ => _.GetCustomAttribute<DisplayNameAttribute>() != null && _.GetCustomAttribute<System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute>() == null);

    protected async virtual Task<Result> RefreshSimilar(string SelectedProperty, object SelectedValue, CancellationToken cancellationToken)
    {
        try
        {
            if (SimilarNode == null)
                return Result.Ok();

            if (string.IsNullOrWhiteSpace(SelectedProperty) || SelectedValue == null)
            {
                await DispatcherService.InvokeAsync(() => SimilarNode.Text = $"شبيه بما تبحث عنه :: (0)");
                return Result.Ok();
            }

            var parameterExpression = Expression.Parameter(typeof(TEntity), "_model");

            var tempNodes = new List<NodeStringDecoy>();

            foreach (var member in SimilarMemberExpressions)
            {
                if (cancellationToken.IsCancellationRequested)
                    return Result.Warning(Resources.UserCancelled, Resources.SimilarNode);

                var memberName = member.Name;

                var similarCount = await _mediator.Send(new GetCountQuery<TEntity,object>(
                        await _mediator.Send(
                            new GetQueryableEntitiesAsQuery<TEntity, object>(
                                new SelectorRequestConfig<TEntity, object>(
                                    Select:
                                    Expression.Lambda<Func<TEntity, object>>(
                                        GetSelectedPropertyExpression(memberName, parameterExpression).ToReturnType(typeof(object)),
                                        parameterExpression),
                                    Where:
                                    Expression.Lambda<Func<TEntity, bool>>(
                                        Expression.Equal(
                                            Expression.Property(parameterExpression, SelectedProperty).ToReturnType(typeof(object)),
                                            Expression.Constant(SelectedValue)),
                                        parameterExpression)), true),
                            cancellationToken)), cancellationToken);

                var memberDisplayName = member.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? memberName;

                tempNodes.Add(
                    new NodeStringDecoy(
                        $"{memberDisplayName} :: ({similarCount})",
                        member,
                        similarCount > 0));
            }

            await DispatcherService.InvokeAsync(() =>
            {
                SimilarNode.Text = $"شبيه بما تبحث عنه :: ({SimilarMemberExpressions.Count()})";
                SimilarNode.UpdateChildren(tempNodes);
                //SimilarNode.HasUnrealizedChildren = SimilarMemberExpressions.Count() > 0;
            });

            return Result.Ok(Resources.OperationSuccess, Resources.SimilarNode);
        }
        catch (OperationCanceledException)
        {
            return Result.Warning(Resources.UserCancelled, Resources.SimilarNode);
        }
        catch (Exception ex)
        {
            return Result.Error(Resources.FailedLoadAuxillarySimilarNode, ex.GetExceptionDescription());
        }
    }

    protected async virtual Task<Result> LoadSimilarChildren(NodeStringDecoy similarNode, string SelectedProperty, object SelectedValue, CancellationToken token)
    {
        try
        {
            var parameterExpression = Expression.Parameter(typeof(TEntity), "_model");
            var groupParameterExpression = Expression.Parameter(typeof(IGrouping<object, TEntity>), "_group");
            var member = similarNode.Tag as PropertyInfo;

            Expression<Func<IAsyncRelayCommand<NodeStringDecoy>>> _childClickCommand = () => NodeIdTappedCommand;
            Expression<Func<IRelayCommand<NodeStringDecoy>>> _nodeClickCommand = () => SimilarNodeValueTappedCommand;

            var memberName = member.Name;

            var nodeStringTitle =
                Expression.Call(
                    typeof(string),
                    nameof(string.Format),
                    null,
                    Expression.Constant("{0} :: {1}", typeof(string)),
                    GetSelectedPropertyExpression(memberName, parameterExpression).GetMaxForProperty<TEntity>(groupParameterExpression).ToReturnType(typeof(object)),
                    Expression.Call(
                        null,
                        typeof(Enumerable)
                        .GetMethods(BindingFlags.Public | BindingFlags.Static)
                        .First(_ => _.Name == nameof(Enumerable.Count) && _.GetParameters().Length == 1)
                        .MakeGenericMethod(typeof(TEntity)),
                        groupParameterExpression).ToReturnType(typeof(object)));

            var nodeChildrenExpression =
                Expression.Call(
                    null,
                    typeof(Enumerable)
                    .GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .First(_ => _.Name == nameof(Enumerable.Select))
                    .MakeGenericMethod(typeof(TEntity), typeof(NodeStringDecoy)),
                    groupParameterExpression,
                    Expression.Lambda<Func<TEntity, NodeStringDecoy>>(
                        Expression.MemberInit(
                            Expression.New(
                                typeof(NodeStringDecoy).GetConstructor(new[] { typeof(string), typeof(object), typeof(IEnumerable<NodeStringDecoy>) }),
                                Expression.Call(Expression.Property(parameterExpression, nameof(IBaseEntity.Id)), nameof(ToString), null),
                                Expression.Property(parameterExpression, nameof(IBaseEntity.Id)).ToReturnType(typeof(object)),
                                Expression.Constant(null, typeof(IEnumerable<NodeStringDecoy>))),
                            Expression.Bind(
                                typeof(NodeStringDecoy).GetProperty(nameof(NodeStringDecoy.ClickCommand)),
                                _childClickCommand.Body)),
                        parameterExpression));

            var Similar = _mediator.CreateStream(
                new GetGroupedEntitiesAsStreamQuery<TEntity, object,NodeStringDecoy>(
                    new GroupingRequestConfig<TEntity, object, NodeStringDecoy>(
                        Where:
                        Expression.Lambda<Func<TEntity, bool>>(
                            Expression.Equal(
                                Expression.Property(parameterExpression, SelectedProperty).ToReturnType(typeof(object)),
                                Expression.Constant(SelectedValue).ToReturnType(typeof(object))),
                            parameterExpression),
                        GroupBy:
                        Expression.Lambda<Func<TEntity, object>>(Expression.Property(parameterExpression, memberName).ToReturnType(typeof(object)), parameterExpression),
                        GroupResultSelect:
                        Expression.Lambda<Func<IGrouping<object, TEntity>, NodeStringDecoy>>(
                            Expression.MemberInit(
                                Expression.New(
                                    typeof(NodeStringDecoy).GetConstructor(new[] { typeof(string), typeof(object), typeof(IEnumerable<NodeStringDecoy>) }),

                                    nodeStringTitle,

                                    Expression.New(
                                        typeof(SimilarValueNodeRecord).GetConstructor(new[] { typeof(string), typeof(object) }),
                                        Expression.Constant(member.Name),
                                        GetSelectedPropertyExpression(memberName, parameterExpression).GetMaxForProperty<TEntity>(groupParameterExpression).ToReturnType(typeof(object))),

                                    nodeChildrenExpression),

                                Expression.Bind(
                                        typeof(NodeStringDecoy).GetProperty(nameof(NodeStringDecoy.ClickCommand)),
                                        _nodeClickCommand.Body)),

                            groupParameterExpression))),
                    token);

            await DispatcherService.InvokeAsync(SimilarNode.ClearChildren);

            await foreach (var item in Similar)
            {
                await DispatcherService.InvokeAsync(() => SimilarNode.AddChild(item));
            }

            return Result.Ok(Resources.OperationSuccess, Resources.SimilarNode);
        }
        catch (OperationCanceledException)
        {
            return Result.Warning(Resources.UserCancelled, Resources.SimilarNode);
        }
        catch (Exception ex)
        {
            return Result.Error(Resources.FailedLoadAuxillarySimilarNode, ex.GetExceptionDescription());
        }
    }
    #endregion
}