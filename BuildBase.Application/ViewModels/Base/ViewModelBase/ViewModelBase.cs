using DailyTracker.Application.DomainOperations;
using DailyTracker.Application.ViewModels;
using DailyTracker.Base.Application.Services;
using Serilog;

namespace DailyTracker.Base.Application.ViewModels;

public abstract partial class ViewModelBase : RecipientViewModelBase
{
    public ViewModelBase(ICommonServices commonServices, bool isActive = true)
        : base(commonServices.DispatcherService,commonServices.Messenger, isActive)
        => (_mediator,_dialogService, _logService) = (commonServices.Mediator,commonServices.DialogService,commonServices.LogService);

    [ObservableProperty]
    private bool _isEnabled = true;

    protected readonly IDialogService _dialogService;

    protected readonly IMediator _mediator;

    protected readonly ILogger _logService;

    public virtual object CreateArgs()
    {
        return null;
    }

    [RelayCommand]
    private async Task OpenInNewWindow(CancellationToken cancellationToken)
    {
        await _mediator.Send(new OpenInNewWindowCommand(GetType(), CreateArgs()), cancellationToken)
            .ConfigureAwait(false);
    }
}