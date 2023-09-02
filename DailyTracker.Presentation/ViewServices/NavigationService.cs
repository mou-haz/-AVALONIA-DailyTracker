using Avalonia.Threading;
using DailyTracker.Application.Services.Navigation;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;

namespace DailyTracker.Application.Services;

public sealed class NavigationService : INavigationService
{
    private readonly IPageService _pageService;
    private Func<object, Task> NavigatedToPreparationFunction { get; set; } = _ => Task.CompletedTask;
    public NavigationService(IPageService pageService)
    {
        _pageService = pageService;
    }

    public INavigationInstance ConfigureNavigatedToPreparationFunction(Func<object, Task> navigatedToPreparationFunction)
    {
        NavigatedToPreparationFunction = navigatedToPreparationFunction;
        return this;
    }

    public static int MainViewId { get; }

    public bool IsMainView => true;

    public object Content => Frame?.Content;
    public Frame Frame { get; private set; }

    public bool CanGoBack => Frame?.CanGoBack ?? false;
    public bool CanGoForward => Frame?.CanGoForward ?? false;
    public bool CanNavigate => Frame is not null;

    //public void GoBack() => Frame.GoBack();  modded ?
    public async Task GoBack()
    {
        var currentPage = Content?.GetType();
        do
        {
            Frame?.GoBack();
        }
        while (Content?.GetType() == currentPage && CanGoBack);

        await NavigatedToPreparationFunction(Content).ConfigureAwait(false);
    }

    public async Task GoForward()
    {
        Frame?.GoForward();
        await NavigatedToPreparationFunction(Content).ConfigureAwait(false);
    }

    public void Initialize(object frame, bool ClearHistory = false)
    {
        Frame = frame as Frame;

        if (Frame is null)
        {
            return;
        }

        Frame.CacheSize = Frame.CacheSize > 4 ? 4 : Frame.CacheSize;

        if (!ClearHistory)
        {
            return;
        }

        Frame.Navigate(typeof(UserControl));
        ClearNavigationHistory();
        //Frame.Content = null;
    }

    public object GetContentNavigationArgs =>
        Content is IPageWithViewModel viewModelPage && viewModelPage.PageViewModel is IPageViewModel _viewModelBase
        ? _viewModelBase.NavigationArgs : null;

    public Type GetContentViewModelType => _pageService.GetViewModelType(Content?.GetType() ?? null);
    public Type GetBackViewModel => _pageService.GetViewModelType(Frame?.BackStack.FirstOrDefault()?.SourcePageType ?? null);
    public Type GetForwardViewModel => _pageService.GetViewModelType(Frame?.ForwardStack.FirstOrDefault()?.SourcePageType ?? null);

    public Task<bool> Navigate<TViewModel>(object parameter = null)
    {
        return Navigate(typeof(TViewModel), parameter);
    }

    public void ClearNavigationHistory()
    {
        Frame.BackStack.Clear();
        Frame.ForwardStack.Clear();
    }

    //public async Task UpdateUILanguage()
    //{
    //    await Frame.ClearHistory(_ => HandleContentFunc(_));

    //    async Task HandleContentFunc(object _content)
    //    {
    //        var _navArg = _content is IPageWithViewModel viewModelPage
    //            ? viewModelPage.PageViewModel is IPageViewModel _viewModelBase ? _viewModelBase.NavigationArgs : null
    //            : null;

    //        await Navigate(_pageService.GetViewModelType(_content.GetType()), _navArg);
    //    }
    //}
    
    public async Task<bool> Navigate(Type viewModelType, object parameter = null)
    {
        return await Navigate(viewModelType, parameter, null).ConfigureAwait(false);
    }

    public async Task<bool> Navigate(Type viewModelType, object parameter = null, NavigationTransitionInfo navigationTransitionInfo = null)
    {
        Microsoft.AppCenter.Analytics.Analytics.TrackEvent($"Navigating", new Dictionary<string, string>()
        {
            { "pageType: ",viewModelType?.ToString() },
            { "parameter: ",parameter?.ToString() },
        });

        await CheckAndHandleINavigatedFrom().ConfigureAwait(false);

        if (Frame == null)
        {
            throw new InvalidOperationException("Navigation frame not initialized.");
        }

        var result = await Dispatcher.UIThread.InvokeAsync(() => Frame.Navigate(_pageService.GetPageType(viewModelType), parameter, navigationTransitionInfo));

        await NavigatedToPreparationFunction(Content).ConfigureAwait(false);

        await CheckAndHandleINavigatedTo(parameter).ConfigureAwait(false);

        return result;
    }

    private async Task CheckAndHandleINavigatedFrom()
    {
        if (Content is not IPageWithViewModel viewModelPage)
        {
            return;
        }
        if (viewModelPage.PageViewModel is not INavigatedFrom navigatedFrom)
        {
            return;
        }
        await navigatedFrom.OnNavigatedFrom().ConfigureAwait(false);
    }

    private async Task CheckAndHandleINavigatedTo(object param)
    {
        if (Content is not IPageWithViewModel viewModelPage)
        {
            return;
        }
        if (viewModelPage.PageViewModel is not INavigatedTo navigatedTo)
        {
            return;
        }
        await navigatedTo.OnNavigatedTo(param).ConfigureAwait(false);
    }

    public async Task<int> CreateNewViewAsync<TViewModel>(object parameter = null)
    {
        return await CreateNewViewAsync(typeof(TViewModel), parameter).ConfigureAwait(false);
    }

    public async Task<int> CreateNewViewAsync(Type viewModelType, object parameter = null)
    {
        var viewId = 0;

        //var newView = new Window();
        //await Dispatcher.UIThread.InvokeAsync(() =>
        //{
        //    var frame = new Frame();
        //    frame.FlowDirection = FlowDirection.RightToLeft;

        //    var args = new ShellArgs(viewModelType, parameter);
        //    frame.Navigate(typeof(ShellView), args);

        //    newView.Content = frame;
        //    newView.Activate();
        //    //viewId = newView.Id
        //});

        return viewId;
    }

    public void SetListDataItemForNextConnectedAnimation(object item)
    {
        //Frame?.SetListDataItemForNextConnectedAnimation(item);
    }
}