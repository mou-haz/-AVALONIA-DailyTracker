using Avalonia.Threading;
using DailyTracker.Base.Application.Utilities.Navigation.NavigableInterfaces;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;
using Microsoft.Extensions.DependencyInjection;

namespace DailyTracker.Application.Services;

public sealed class NavigationService : INavigationService
{
    private readonly IPageService _pageService;
    private Func<object, Task> NavigatedToPreparationFunction { get; set; } = _ => Task.CompletedTask;

    public NavigationService(IPageService pageService)
    {
        _pageService = pageService;
    }

    public INavigationInstance ConfigureNavigatedToPreparationFunction(
        Func<object, Task> navigatedToPreparationFunction)
    {
        NavigatedToPreparationFunction = navigatedToPreparationFunction;
        return this;
    }

    public static int MainViewId { get; }

    public bool IsMainView => true;

    public object Content => Dispatcher.UIThread.Invoke(() => Frame?.Content);
    public Frame Frame { get; private set; }

    public bool CanGoBack => Dispatcher.UIThread.Invoke(() => Frame?.CanGoBack ?? false);
    public bool CanGoForward => Dispatcher.UIThread.Invoke(() => Frame?.CanGoForward ?? false);
    public bool CanNavigate => Frame is not null;

    //public void GoBack() => Frame.GoBack();  modded ?
    public async Task GoBack()
    {
        var currentPage = Content?.GetType();
        do
        {
            Dispatcher.UIThread.Invoke(() => Frame?.GoBack());
        } while (Content?.GetType() == currentPage && CanGoBack);

        await NavigatedToPreparationFunction(Content).ConfigureAwait(false);
    }

    public async Task GoForward()
    {
        Dispatcher.UIThread.Invoke(() => Frame?.GoForward());
        await NavigatedToPreparationFunction(Content).ConfigureAwait(false);
    }

    public Task<int> CreateNewViewAsync<T>(Type viewModelType, T parameter = default) =>
        throw new NotImplementedException();

    public void Initialize(object frame, bool ClearHistory = false)
    {
        Frame = frame as Frame;

        if (Frame is null)
        {
            return;
        }

        //Frame.NavigationPageFactory = new CustomNavigationFactory();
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
        (Content is IPageWithViewModel { PageViewModel: IPageViewModel _viewModelBase }
            ? _viewModelBase.GetNavigationArgs()
            : null)!;

    public Type GetContentViewModelType { get; private set; }

    public Type GetBackViewModel =>
        _pageService.GetViewModelType(Frame?.BackStack.FirstOrDefault()?.SourcePageType ?? null);

    public Type GetForwardViewModel =>
        _pageService.GetViewModelType(Frame?.ForwardStack.FirstOrDefault()?.SourcePageType ?? null);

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

    public Task<bool> Navigate<TViewModel>()
    {
        return Dispatcher.UIThread.InvokeAsync(() => Navigate<object>(typeof(TViewModel)));
    }

    public Task<bool> Navigate<TViewModel, T>(T parameter = default, object navigationTransitionInfo = null)
    {
        return NavigateInternal(ContentHandleFunc, typeof(TViewModel), parameter, navigationTransitionInfo);

        Task ContentHandleFunc(object content)
        {
            if (content is IPageWithViewModel<TViewModel> _iPage)
            {
                return TestHandleIPageWithViewModel(_iPage, parameter);
            }

            return Task.CompletedTask;
        }
    }

    public Task<bool> Navigate<T>(Type viewModelType, T parameter = default,
        object navigationTransitionInfo = null)
    {
        return NavigateInternal(ContentHandleFunc, viewModelType, parameter, navigationTransitionInfo);

        Task ContentHandleFunc(object content)
        {
            if (content is IPageWithViewModel _iPage)
            {
                return TestHandleIPageWithViewModel(_iPage, viewModelType, parameter);
            }

            return Task.CompletedTask;
        }
    }

    private Task<bool> NavigateInternal<T>(Func<object, Task> contentHandleTask, Type viewModelType,
        T parameter = default, object TransitionInfo = null) =>
        NavigateForFrame(Frame, contentHandleTask, viewModelType, parameter, TransitionInfo);

    private async Task<bool> NavigateForFrame<T>(Frame frame, Func<object, Task> setViewModelTask, Type viewModelType,
        T parameter = default, object TransitionInfo = null)
    {
        var stopwatch = Stopwatch.StartNew();
        Debug.WriteLine($"begin Navigate To {viewModelType.Name} {stopwatch.ElapsedMilliseconds} ms");

        try
        {
            // Analytics.TrackEvent($"Navigating", new Dictionary<string, string>()
            // {
            //     { "pageType: ",viewModelType?.ToString() },
            //     { "parameter: ",parameter?.ToString() },
            // });
        }
        finally
        {

        }

        Debug.WriteLine(
            $"Navigate To {viewModelType.Name}: Analytics.TrackEvent done {stopwatch.ElapsedMilliseconds} ms");

        var navigationTransitionInfo = TransitionInfo as NavigationTransitionInfo;

        var content = Dispatcher.UIThread.Invoke(() => frame.Content);
        await CheckAndHandleINavigatedFrom(content).ConfigureAwait(false);

        Debug.WriteLine(
            $"Navigate To {viewModelType.Name}: CheckAndHandleINavigatedFrom done {stopwatch.ElapsedMilliseconds} ms");

        if (frame == null)
        {
            throw new InvalidOperationException("Navigation frame not initialized.");
        }

        //var view = Ioc.Default.GetService(_pageService.GetPageType(viewModelType));
        //var result = frame.NavigateFromObject(view, new FluentAvalonia.UI.Navigation.FrameNavigationOptions() { IsNavigationStackEnabled = true, TransitionInfoOverride = navigationTransitionInfo });
        var result = frame.Navigate(_pageService.GetPageType(viewModelType), parameter, navigationTransitionInfo);
        GetContentViewModelType = viewModelType;

        Debug.WriteLine($"Navigate To {viewModelType.Name}: frame.Navigate done {stopwatch.ElapsedMilliseconds} ms");

        content = Dispatcher.UIThread.Invoke(() => frame.Content);

        await setViewModelTask(content).ConfigureAwait(false);

        await NavigatedToPreparationFunction(content).ConfigureAwait(false);

        Debug.WriteLine($"Navigate To {viewModelType.Name}: setViewModelTask done {stopwatch.ElapsedMilliseconds} ms");

        await CheckAndHandleINavigatedTo(content, parameter).ConfigureAwait(false);

        Debug.WriteLine(
            $"Navigate To {viewModelType.Name}: NavigatedToPreparationFunction done {stopwatch.ElapsedMilliseconds} ms");

        stopwatch.Stop();
        Debug.WriteLine(
            $"Navigate To {viewModelType.Name}: CheckAndHandleINavigatedTo done {stopwatch.ElapsedMilliseconds} ms");

        return result;
    }

    private Task TestHandleIPageWithViewModel<T>(IPageWithViewModel page, Type viewModelType, T parameter)
    {
        if (page.PageViewModel is not null)
        {
            return Task.CompletedTask;
        }

        var _viewModel = Ioc.Default.GetRequiredService(viewModelType);
        return page.SetViewModel(_viewModel);
    }

    private static async Task TestHandleIPageWithViewModel<TViewModel, T>(IPageWithViewModel<TViewModel> _iPage,
        T parameter)
    {
        var _viewModel = Ioc.Default.GetRequiredService<TViewModel>();

        //viewModel is set as quickly as possible so in case the viewModel OnNavigated will do anything related to navigation and need its navService setup.
        await _iPage.SetViewModelImpl(_viewModel).ConfigureAwait(false);
    }

    private Task CheckAndHandleINavigatedFrom(object content) =>
        content is IPageWithViewModel { PageViewModel: INavigatedFrom navigatedFrom }
            ? navigatedFrom.OnNavigatedFrom()
            : Task.CompletedTask;

    private Task CheckAndHandleINavigatedTo<T>(object content, T param) =>
        content is IPageWithViewModel { PageViewModel: INavigatedToBase navigatedTo }
            ? navigatedTo.OnNavigatedTo(param)
            : Task.CompletedTask;

    public Task<int> CreateNewViewAsync<TViewModel>(object parameter = null) =>
        CreateNewViewAsync(typeof(TViewModel), parameter);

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

    public async Task UpdateHistoryAsync(INavigationInstance source)
    {
        if (source is not NavigationService navService || navService.Frame is null)
        {
            return;
        }

        Frame = navService.Frame;
        //foreach (var page in navService.Frame.BackStack)
        //{
        //    await Navigate(page.SourcePageType, page.Parameter, page.NavigationTransitionInfo);
        //}

        //if (Content is IPageWithViewModel pageWithViewModel && pageWithViewModel.PageViewModel is ViewModelBase viewModelBase)
        //{
        //    var args = await viewModelBase.CreateArgs();
        //    await Navigate(viewModelBase.GetType(), args);
        //}
    }
    
    public void SetListDataItemForNextConnectedAnimation(object item)
    {
        //Frame?.SetListDataItemForNextConnectedAnimation(item);
    }

    public Task<int> CreateNewViewAsync<TViewModel, T>(T parameter = default) => throw new NotImplementedException();

    public Task CloseViewAsync() => throw new NotImplementedException();
    public Task UpdateUILanguage() => throw new NotImplementedException();
}

public sealed class CustomNavigationFactory : INavigationPageFactory
{
    public Control GetPage(Type srcType)
    {
        return Ioc.Default.GetService(srcType) as Control;
    }

    public Control GetPageFromObject(object target)
    {
        return null;
    }
}