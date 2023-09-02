namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDetailsViewModel<TModel, TEntity>
{
    protected async override Task OnShowErrors()
    {
        await _dialogService.ShowAsync(Resources.ValidateInput, EditableItem.AllErrors)
            .ConfigureAwait(false);
    }

    [ObservableProperty]
    private TModel _item = null;
    async partial void OnItemChanged(TModel value)
    {
        EditableItem ??= new();
        await SilentEditableItemMerge(value).ConfigureAwait(false);
    }

    #region ItemOperations

    protected async override Task OnAdd(CancellationToken cancellationToken)
    {
        EditableItem.Validate();
        if (EditableItem.HasErrors)
        {
            AddCommand.NotifyCanExecuteChanged();
            return;
        }

        await DecorateTask(ExecuteAddEditableItem(cancellationToken), $"{Resources.AddOperation} {ViewName}", AddCancelCommand).ConfigureAwait(false);
    }

    private async Task ExecuteAddEditableItem(CancellationToken cancellationToken)
    {
        await _mediator.Send(new InsertEntityCommand<TEntity>(EditableItem.GetBaseEntity()), cancellationToken)
            .ConfigureAwait(false);

        await FinalizeAfterItemOperationDone().ConfigureAwait(false);
    }

    protected async override Task OnSave(CancellationToken cancellationToken)
    {
        EditableItem.Validate();
        if (EditableItem.HasErrors)
        {
            SaveCommand.NotifyCanExecuteChanged();
            return;
        }

        await DecorateTask(ExecuteSaveEditableItem(cancellationToken),$"{Resources.EditOperation} {ViewName}",SaveCancelCommand)
            .ConfigureAwait(false);
    }

    private async Task ExecuteSaveEditableItem(CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateEntitiesCommand<TEntity>(EditableItem.GetBaseEntity()), cancellationToken)
               .ConfigureAwait(false);
        
        await FinalizeAfterItemOperationDone().ConfigureAwait(false);
    }

    protected override bool CanSaveItem()
    {
        return !EditableItem.HasErrors;
    }

    protected async override Task OnDelete(CancellationToken cancellationToken)
    {
        await DecorateTask(ExecuteDeleteEditableItem(cancellationToken),
            $"{Resources.DeletingMsg} {ViewName}", 
            DeleteCancelCommand)
            .ConfigureAwait(false);
    }

    private async Task ExecuteDeleteEditableItem(CancellationToken cancellationToken)
    {
        var CanDeleteResult = await _dialogService.ShowAsync(Resources.ConfirmDeleteTitle,
            Resources.ConfirmDeleteMsg,
            Resources.ConfirmPosResponse,
            Resources.ConfirmNegResponse).ConfigureAwait(false);

        if (!CanDeleteResult.IsOk)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        await _mediator.Send(new DeleteEntitiesCommand<TEntity>(new[] { EditableItem.GetBaseEntity() }), cancellationToken)
               .ConfigureAwait(false);

        await FinalizeAfterItemOperationDone().ConfigureAwait(false);
    }

    private async Task FinalizeAfterItemOperationDone()
    {
        await DispatcherService.InvokeAsync(async () =>
        {
            Item.Merge(new TModel());

            SelectedValue = null;
            SelectedProperty = null;

            if (IsItemSelected)
            {
                await CancelEdit(true).ConfigureAwait(false);
            }
            else
            {
                await SilentEditableItemMerge(Item).ConfigureAwait(false);
                SendTabTitleMessage($"تبويب {ViewName}");
            }

            await SilentUpdateValidationEditing().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    protected override void OnEdit()
    {
        StatusReady();
        BeginEdit();
    }

    public void BeginEdit()
    {
        if (!IsEditMode)
        {
            IsEditMode = true;
            IsAutoFillEnabled = false;

            EditableItem.Merge(Item);
        }
    }

    /// <summary>
    /// reset editable item to item if not equal, if equal reset to new instance
    /// </summary>
    protected async override Task OnReset(CancellationToken cancellationToken = default)
    {
        if (EditableItem.Equals(Item))
        {
            Item.Merge(new TModel());
        }

        await SilentEditableItemMerge(Item).ConfigureAwait(false);

        SelectedValue = null;
        SelectedProperty = null;

        OnSelectedValueChanged(null, new PropertyChangedEventArgs(""));
    }

    /// <summary>
    /// Pressing cancel while editing cancels all changes and return to edit/delete interface
    /// pressing in edit/delete interface cancels changes if any, if there's none, reset the editable item 
    /// and return to add interface
    /// </summary>
    protected async override Task OnCancel(CancellationToken cancellationToken =default)
    {
        StatusReady();
        await CancelEdit().ConfigureAwait(false);
    }

    public async Task CancelEdit(bool cancelAll = false)
    {
        if (IsEditMode)
        {
            IsEditMode = false;
            IsAutoFillEnabled = true;

            if (!cancelAll)
            {
                return;
            }
        }

        if (IsItemSelected)
        {
            await CancelItemSelection().ConfigureAwait(false);
            await SilentEditableItemMerge(Item).ConfigureAwait(false);

            if (!cancelAll)
            {
                return;
            }
        }
    }

    public virtual Task CancelItemSelection()
    {
        Item.UpdateId();

        IsItemSelected = false;

        SendTabTitleMessage($"تبويب {ViewName}");
        return Task.CompletedTask;
    }

    private async Task SilentEditableItemMerge(TModel newInstance)
    {
        await PausePropertyUpdates().ConfigureAwait(false);
        
        await DispatcherService.InvokeAsync(() => EditableItem.Merge(newInstance))
            .ConfigureAwait(false);

        await ResumePropertyUpdates().ConfigureAwait(false);
    }

    private async Task SilentEditableItemNonEmptyMerge(TModel newInstance)
    {
        await PausePropertyUpdates().ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => EditableItem.NonEmptyMerge(newInstance))
            .ConfigureAwait(false);

        await ResumePropertyUpdates().ConfigureAwait(false);
    }

    #endregion
}
