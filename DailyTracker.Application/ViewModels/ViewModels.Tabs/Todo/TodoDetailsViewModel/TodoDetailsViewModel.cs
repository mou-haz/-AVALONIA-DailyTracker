namespace DailyTracker.Application.ViewModels;

public sealed partial class TodoDetailsViewModel : GenericDetailsViewModel<TodoModel,TodoEntity>
{
    public override string ViewName => Resources.Todos;

    public TodoDetailsViewModel(ICommonServices commonServices) : base(commonServices)
    {
    }

    protected async override Task<TodoEntity> GetEntityById(long Id, CancellationToken cancellationToken)
    {
        return await _mediator.CreateStream(
            new GetEntitiesStreamQuery<TodoEntity>(
                new BaseRequestConfig<TodoEntity>(
                    Where: _ => _.Id == Id,
                    Take: 1,
                    AdditionalConfig: new TodoAdditionalConfig(IncludeCheckpoints:true))),
                cancellationToken)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    protected override void OnSelectedValueChanged(object sender, PropertyChangedEventArgs e)
    {
        if (ShouldUpdateDuration())
        {
            OnUpdateDuration();
        }

        base.OnSelectedValueChanged(sender, e);

        bool ShouldUpdateDuration() => e.PropertyName == nameof(TodoModel.StartDate) || e.PropertyName == nameof(TodoModel.DoneDate);
    }

    [RelayCommand]
    private void OnUpdateDuration()
    {
        if (IgnoreUpdatingDuration())
        {
            return;
        }
        
        EditableItem.Duration = Math.Floor(EditableItem.DoneDate.Value.Subtract(EditableItem.StartDate).TotalMinutes);

        bool IgnoreUpdatingDuration() => /*IsLoading ||*/ EditableItem?.DoneDate is null;
    }

    public async override Task CancelItemSelection()
    {
        await base.CancelItemSelection().ConfigureAwait(false);

        foreach (var checkPoint in Item.Checkpoints)
        {
            checkPoint.UpdateId();
        }
    }

    protected async override Task<IEnumerable<string>> GetSuggested(string propertyName, string propertyCurrentValue)
    {
        return propertyName switch
        {
            var e when e == nameof(TodoEntity.Notes) =>
            await _mediator.CreateStream(new GetEntitiesAsStreamQuery<TodoEntity, string>(
                new SelectorRequestConfig<TodoEntity, string>(
                    Where: _ => _.Notes.ToLower().Contains(propertyCurrentValue.ToLower()),
                    Select: _ => _.Notes/*.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)*/), true))
            .ToListAsync()
            .ConfigureAwait(false),

            //var e when e == nameof(TodoEntity.Notes) =>
            //_mediator.CreateStream(new GetEntitiesAsStreamQuery<TodoEntity, string[]>(
            //    new SelectorRequestConfig<TodoEntity, string[]>(
            //        Where: _ => _.Notes.ToLower().Contains(propertyCurrentValue.ToLower()),
            //        Select: _ => _.Notes.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)),
            //    false))
            //.ToEnumerable()
            //.SelectMany(_ => _)
            //.Distinct(),

            var e when e == nameof(CheckpointEntity.Name) =>
            await _mediator.CreateStream(new GetEntitiesAsStreamQuery<CheckpointEntity, string>(
                new SelectorRequestConfig<CheckpointEntity, string>(
                    Where: _ => _.Name.ToLower().Contains(propertyCurrentValue.ToLower()),
                    Select: _ => _.Name), true))
            .ToListAsync()
            .ConfigureAwait(false),

            _ => await base.GetSuggested(propertyName, propertyCurrentValue).ConfigureAwait(false)
        };
    }

    #region CheckpointsCommands
    [RelayCommand]
    private void OnSelectionChanged()
    {
        DeleteCheckpointCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void OnAddCheckpoint()
    {
        EditableItem.Checkpoints.Add(new()
        {
            TodoId = EditableItem.Id,

            CheckpointStartdate =
            (EditableItem.Checkpoints?.Select(check => check.CheckpointDonedate).Max())
            ?? EditableItem.StartDate,

            CheckpointDonedate = EditableItem.DoneDate ?? DateTime.Now
        });
    }

    [RelayCommand(CanExecute = nameof(CanDeleteCheckpoints))]
    private void OnDeleteCheckpoint(IList<object> selectedCheckpoints)
    {
        EditableItem.Checkpoints = EditableItem.Checkpoints.Except(selectedCheckpoints.Cast<CheckpointModel>()).AsObservableCollection();
        DeleteCheckpointCommand.NotifyCanExecuteChanged();
    }

    private bool CanDeleteCheckpoints(IList<object> selectedCheckpoints) =>
        !selectedCheckpoints.IsNullOrEmptyAs<CheckpointModel>();
    #endregion
}