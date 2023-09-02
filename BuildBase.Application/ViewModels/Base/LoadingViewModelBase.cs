using System.Windows.Input;
using DailyTracker.Base.Application.Services;

namespace DailyTracker.Base.Application.ViewModels;

public abstract partial class LoadingViewModelBase : ObservableObject
{
    public IDispatcherService DispatcherService { get; protected set; }

    public LoadingViewModelBase(IDispatcherService dispatcherService) => DispatcherService = dispatcherService;

    [ObservableProperty]
    private bool _isBusy = false;

    [ObservableProperty]
    private LoadingItem loadingItem;

    public async virtual void Load()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            LoadingItem = new LoadingItem();
        }).ConfigureAwait(false);
    }

    public async virtual void Unload()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            LoadingItem = null;
        }).ConfigureAwait(false);
    }

    public async Task StartLoading(LoadingItem item)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            IsBusy = true;

            LoadingItem.Merge(item);
        }).ConfigureAwait(false);

        await Task.Delay(50).ConfigureAwait(false);
    }

    public async Task StartLoading(string loadingMessage, double Max = 0, ICommand Cancel = null)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            IsBusy = true;

            LoadingItem = new LoadingItem()
            {
                Maximum = Max,
                Message = loadingMessage,
                CancellationCommand = Cancel,
            };
        }).ConfigureAwait(false);

        await Task.Delay(50).ConfigureAwait(false);
    }

    public async Task UpdateLoadingItem(LoadingItem item)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            LoadingItem.Merge(item);
        }).ConfigureAwait(false);
    }

    public async Task UpdateLoadingProgress(double Progress)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            LoadingItem.Progress = Progress;
        }).ConfigureAwait(false);
    }

    public void UpdateLoadingProgress(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
    }

    public async Task UpdateLoadingMessage(string Message)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            LoadingItem.Message = Message;
        }).ConfigureAwait(false);
    }

    public async Task EndLoading()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            IsBusy = false;
        }).ConfigureAwait(false);
    }
}