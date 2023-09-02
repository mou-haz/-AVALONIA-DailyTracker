namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDetailsViewModel<TModel, TEntity>
{
    [ObservableProperty]
    private bool ignorePropertyUpdates = false;

    [ObservableProperty]
    private string selectedProperty = "";

    [ObservableProperty]
    private object selectedValue;

    [RelayCommand]
    private void OnSelectProperty(string PropertyName)
    {
        SelectedProperty = PropertyName;
        
        //this in addition to AutoSuggestBoxWithSelectionCommandSuggestionSource needed so that even 
        //if full text written before suggestion choosen still works
        EditableItem.NotifyChanges(SelectedProperty);
    }

    protected async virtual void OnSelectedValueChanged(object sender, PropertyChangedEventArgs e)
    {
        if (ShouldIgnorePropertyUpdates(e.PropertyName))
        {
            return;
        }

        if (await HandlePropertyChanged(e).ConfigureAwait(false))
        {
            await HandleAutoFilling().ConfigureAwait(false);
            SendTabTitleMessage($"تبويب {ViewName}: {SelectedValue}");
        }

        await DispatcherService.InvokeAsync(() =>
        {
            AddCommand.NotifyCanExecuteChanged();
            SaveCommand.NotifyCanExecuteChanged();

            OnPropertyChanged(nameof(IsValid));
        }).ConfigureAwait(false);
    }

    private static bool ShouldIgnorePropertyUpdates(string PropertyName)
    {
        return PropertyName == nameof(BaseModel.SubmissionResult) ||
                PropertyName == nameof(BaseModel.IsSubmissionSuccess) ||
                PropertyName == nameof(BaseModel.IsSubmissionFail);
    }

    private async Task<bool> HandlePropertyChanged(PropertyChangedEventArgs e)
    {
        if (IgnorePropertyUpdates || (SelectedProperty is not null && e.PropertyName != SelectedProperty))
        {
            return false;
        }

        if (SelectedProperty is null)
        {
            await DispatcherService.InvokeAsync(() =>
            {
                SendTabTitleMessage($"تبويب {ViewName}");
            }).ConfigureAwait(false);

            return false;
        }

        var _currentSelected = EditableItem.GetType().GetProperty(SelectedProperty).GetValue(EditableItem);
        if (_currentSelected == SelectedValue)
        {
            return false;
        }

        SelectedValue = _currentSelected;
        return true;
    }

    private async Task HandleAutoFilling()
    {
        if (!IsAutoFillEnabled)
        {
            return;
        }

        var tokenSource = new CancellationTokenSource(15000);

        await DecorateTask(UpdateFiller(tokenSource.Token), "تحميل البيانات للعناصر الشبيهة", tokenSource.GetCancellationCommand())
            .ConfigureAwait(false);
    }

    private async Task UpdateFiller(CancellationToken cancellationToken)
    {
        var Filler = new TModel().UpdateSource(
                        await _mediator.Send(
                            new GetDistinctEntityQuery<TEntity>(
                                SelectedProperty, SelectedValue, EditableItem.GetBaseEntity()),
                            cancellationToken).ConfigureAwait(false)) as TModel;

        await DispatcherService.InvokeAsync(async () =>
        {
            Messenger.Send(new SelectedPropValChangedMessage(SelectedValue, SelectedProperty),
                ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);

            await SilentEditableItemNonEmptyMerge(Filler).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }
}