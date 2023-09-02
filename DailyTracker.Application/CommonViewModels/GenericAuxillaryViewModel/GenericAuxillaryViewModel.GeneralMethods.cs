namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericAuxillaryViewModel<TModel, TEntity>
{
    public override void Load()
    {
        base.Load();

        Messenger.Register<GenericAuxillaryViewModel<TModel, TEntity>, SelectedPropValChangedMessage, int>(this, UnitChannelId, Receive);
        
        TreeNodes =
            new ObservableCollection<NodeStringDecoy>(
                new[]
                {
                    RecentNode,
                    SimilarNode,
                    PreviousNode,
                    RequiredNode
                }
                .Where(_ => _ is not null && _.Children is not null && _.Children.Any()));
    }

    public override void Unload()
    {
        TreeNodes.Clear();
        base.Unload();
    }

    public async Task LoadAsync(string SelectedProperty = "", string SelectedValue = "")
    {
        var tokenSource = new CancellationTokenSource();

        Load();

        await DecorateTask(
            RefreshAsync(SelectedProperty, SelectedValue, tokenSource.Token),
            "تحميل عناصر القائمة المساعدة",
            tokenSource.GetCancellationCommand()).ConfigureAwait(false);
    }

    public async Task<bool> RefreshAsync(string SelectedProperty = "", string SelectedValue = "",CancellationToken token = default)
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            
            await RefreshSimilar(SelectedProperty, SelectedValue,token).ConfigureAwait(false);

            Debug.Print($"elapsed {GetType().Name} RefreshSimilar {stopwatch.ElapsedMilliseconds} ms");
            stopwatch.Restart();
            
            await RefreshRecent(token).ConfigureAwait(false);

            Debug.Print($"elapsed {GetType().Name} RefreshRecent {stopwatch.ElapsedMilliseconds} ms");
            stopwatch.Restart();
            
            await RefreshPrevious(SelectedProperty,token).ConfigureAwait(false);

            Debug.Print($"elapsed {GetType().Name} RefreshPrevious {stopwatch.ElapsedMilliseconds} ms");
            stopwatch.Restart();
            
            await RefreshRequired(token).ConfigureAwait(false);

            Debug.Print($"elapsed {GetType().Name} RefreshRequired {stopwatch.ElapsedMilliseconds} ms");
            stopwatch.Restart();

            return true;
        }
        catch (Exception ex)
        {
            await LogError(ViewName, Resources.AuxillaryPanelLoad, ex);
            return false;
        }
    }

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await DecorateTask(RefreshAsync(token: token),
            $"{Resources.Refreshing}").ConfigureAwait(false);
    }

    protected async override Task UpdateNodeChildren(NodeStringDecoy decoyViewNode, CancellationToken token = default)
    {
        try
        {
            Result result = null;
            var SelectedProperty = Messenger.Send<SelectedPropertyRequestMessage, int>(UnitChannelId).Response;

            if (PreviousNode?.Children.Contains(decoyViewNode) ?? false)
            {
                result = await LoadPreviousChildren(decoyViewNode, SelectedProperty, token);
            }
            else if (SimilarNode?.Children.Contains(decoyViewNode) ?? false)
            {
                var SelectedValue = Messenger.Send<SelectedValueRequestMessage, int>(UnitChannelId).Response;
                result = await LoadSimilarChildren(decoyViewNode, SelectedProperty, SelectedValue, token);
            }
            else if (decoyViewNode != null && decoyViewNode == PreviousNode)
            {
                result = await UpdatePreviousNode(SelectedProperty, token);
            }
        }
        catch (Exception ex)
        {
            //_notificationSerivce.Show(Resources.AuxillaryPanelLoad,ex);
            await LogError(ViewName, Resources.AuxillaryPanelLoad, ex);
        }
    }

    protected override bool CanUpdateNodeChildren(NodeStringDecoy decoyViewNode)
    {
        return decoyViewNode.HasUnrealizedChildren;
    }

    private Type GetDetailsViewModelType => Messenger.Send(new DetailsViewModelTypeRequest(), UnitChannelId);

    [RelayCommand]
    private Task NodeIdTapped(NodeStringDecoy sender)
    {
        Messenger.Send(new AddTabMessage(
           typeof(GenericDetailsViewModel<TModel, TEntity>),
           "",
           sender.Tag is int _modelId ? new GenericDetailsLoadArgs()
           {
               modelId = _modelId
           } : null),
           UnitChannelId);

        return Task.CompletedTask;
        //if (sender.Tag is int modelId)
        //{
        //    await _mediator.Send(new OpenInNewWindowCommand(GetDetailsViewModelType, new GenericDetailsLoadArgs() { modelId = modelId }));
        //}
    }

    public async void Receive(object recipient, SelectedPropValChangedMessage message)
    {
        var tokenSource = new CancellationTokenSource();

        await DecorateTask(async () =>
        {
            await RefreshPrevious(message.SelectedProperty, tokenSource.Token).ConfigureAwait(false);
            await RefreshSimilar(message.SelectedProperty, message.SelectedValue, tokenSource.Token).ConfigureAwait(false);
        },
        "تحديث عناصر القائمة المساعدة",
        tokenSource.GetCancellationCommand()).ConfigureAwait(false);
    }

    public async void Receive(RecentCountChangedMessage message)
    {
        await LoadAsync().ConfigureAwait(false);
    }
    public async void Receive(EntitiesUpdateMessage<TEntity> message)
    {
        await LoadAsync().ConfigureAwait(false);
    }
}