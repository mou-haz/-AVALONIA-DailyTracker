using DailyTracker.Base.Application.Services;

namespace DailyTracker.Base.Application.ViewModels;

[ObservableRecipient]
public abstract partial class RecipientViewModelBase : LoadingViewModelBase
    ,IRecipient<RefreshMessage>
{
    public RecipientViewModelBase(IDispatcherService dispatcherService, IMessenger messenger, bool isActive = true)
        : base(dispatcherService) => (Messenger, IsActive) = (messenger, isActive);

    public override void Load()
    {
        base.Load();
        IsActive = true;
    }

    public override void Unload()
    {
        IsActive = false;
        base.Unload();
    }

    async void IRecipient<RefreshMessage>.Receive(RefreshMessage message)
    {
        await Task.Run(() => RefreshCommand.TryExecuteAsync());
    }
    
    [RelayCommand]
    protected async virtual Task OnRefresh(CancellationToken token = default)
    {
        await Task.Delay(0, token);
    }
}