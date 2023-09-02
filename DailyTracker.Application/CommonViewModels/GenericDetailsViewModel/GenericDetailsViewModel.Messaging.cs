namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDetailsViewModel<TModel, TEntity>
{
    #region RECEIVE
    public async void Receive(object recipient, UpdateEditableItemValueMessage message)
    {
        if (message.SelectedProperty == nameof(IBaseEntity.Id))
        {
            return;
        }

        await PausePropertyUpdates().ConfigureAwait(false);

        var property = EditableItem
            .GetType()
            .GetProperty(message.SelectedProperty);

        if (property != null && property.SetMethod != null)
        {
            property.SetValue(EditableItem, message.SelectedValue);
        }

        await ResumePropertyUpdates().ConfigureAwait(false);
    }

    public async void Receive(EntitiesDeletedMessage<TEntity> message)
    {
        if (ShouldIgnoreExternalEntityUpdate(message))
        {
            return;
        }

        await CancelEdit().ConfigureAwait(false);
        await DispatcherService.InvokeAsync(() => IsEnabled = false).ConfigureAwait(false);

        StatusMessage(Resources.ExternalEditMsg, MessageType.Warning);
    }

    public async void Receive(EntitiesUpdateMessage<TEntity> message)
    {
        if (ShouldIgnoreExternalEntityUpdate(message))
        {
            return;
        }

        var item = await _mediator.Send(new GetEntityAsQuery<TEntity, TModel>(
            new SelectorRequestConfig<TEntity, TModel>(
                Select: _ => new TModel().UpdateSource(_) as TModel,
                Where: _ => _.Id == Item.Id))).ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => Item.Merge(item));
        await SilentEditableItemMerge(Item).ConfigureAwait(false);

        StatusMessage(Resources.ExternalEditMsg, MessageType.Warning);
    }

    private bool ShouldIgnoreExternalEntityUpdate(EntitiesChangedMessage<TEntity> message) =>
            !IsItemSelected
            || Item is null
            || message.Value is null
            || !message.Value.Any(model => model.Id == Item?.Id && !ReferenceEquals(model, EditableItem.GetBaseEntity()));

    #endregion
}