namespace DailyTracker.Application.ViewModels;

public sealed partial class ProcessDetailsViewModel : GenericDetailsViewModel<ProcessModel,ProcessEntity>
{
    public override string ViewName => Resources.Processes;

    public ProcessDetailsViewModel(ICommonServices commonServices) : base(commonServices)
    {
    }

    protected async override Task<ProcessEntity> GetEntityById(long Id,CancellationToken cancellationToken)
    {
        return await _mediator.CreateStream(
            new GetEntitiesStreamQuery<ProcessEntity>(
                new BaseRequestConfig<ProcessEntity>(
                    Where: _ => _.Id == Id,
                    Take:1,
                    AdditionalConfig: new ProcessAdditionalConfig(IncludeShortcutsChildren:true))),
                cancellationToken)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    protected override void OnSelectedValueChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ProcessModel.NoOutput):
                SelectPropertyCommand.TryExecute();
                goto default;
            default:
                base.OnSelectedValueChanged(sender, e);
                break;
        }
    }
}