using Serilog;

namespace DailyTracker.Base.Application.Services;

public interface ICommonServices
{
    IMediator Mediator { get; }
    IDispatcherService DispatcherService { get; }
    IViewCreator ViewCreator { get; }
    IDialogService DialogService { get; }
    ILogger LogService { get; }
    IMessenger Messenger { get; }
}