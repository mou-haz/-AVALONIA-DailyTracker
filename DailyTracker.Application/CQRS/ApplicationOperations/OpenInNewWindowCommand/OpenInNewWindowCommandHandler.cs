namespace DailyTracker.Application.DomainOperations;

internal sealed class OpenInNewWindowCommandHandler : ICommandHandler<OpenInNewWindowCommand>
{
    private readonly IViewCreator _viewCreator;

    public OpenInNewWindowCommandHandler(IViewCreator viewCreator)
    {
        _viewCreator = viewCreator;
    }

    public async Task Handle(OpenInNewWindowCommand request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await _viewCreator.CreateNewViewAsync(request.ViewModelType, request.Parameter)
            .ConfigureAwait(false);
    }

    private void CheckCommandParams(OpenInNewWindowCommand request)
    {
        Guard.IsNotNull(request.ViewModelType);
    }
}