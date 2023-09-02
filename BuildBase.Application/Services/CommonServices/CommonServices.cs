using Serilog;

namespace DailyTracker.Base.Application.Services;

public sealed class CommonServices : ICommonServices
{
    public CommonServices(
        IDispatcherService contextService,
        IViewCreator viewCreatorService,
        IDialogService dialogService,
        ILogger logService,
        IMessenger messenger,
        IMediator mediator)
    {
        DispatcherService = contextService;
        ViewCreator = viewCreatorService;
        DialogService = dialogService;
        LogService = logService;
        Messenger = messenger;
        Mediator = mediator;
    }

    public IMediator Mediator { get; }
    public IDispatcherService DispatcherService { get; }
    public IViewCreator ViewCreator { get; }
    public IDialogService DialogService { get; }
    public ILogger LogService { get; }
    public IMessenger Messenger { get; }
}