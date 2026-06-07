using System.Threading;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls.Presenters;
using Avalonia.Threading;
using Avalonia.VisualTree;
using DailyTracker.Base.Application.Services.Navigation;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.MVVM.Base.Navigation.NavigableInterfaces;
using DailyTracker.MVVM.Base.ViewModels.Base.Shell;
using DailyTracker.MVVM.Base.ViewModels.Interfaces;
using DailyTracker.Presentation.Extensions;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;
using Microsoft.Extensions.DependencyInjection;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Application.Services;

public sealed class NavigationService(IPageService pageService) : INavigationService
{
    private static readonly EntranceNavigationTransitionInfo DefaultNavigationTransitionInfo = new()
    {
        FromVerticalOffset = 0,
    };

    private Func<object, Task> NavigatedToPreparationFunction { get; set; } = _ => Task.CompletedTask;

    public INavigationInstance ConfigureNavigatedToPreparationFunction(
        Func<object, Task> navigatedToPreparationFunction)
    {
        NavigatedToPreparationFunction = navigatedToPreparationFunction;
        return this;
    }

    public object? Content => Frame?.Content;

    public Frame? Frame { get; private set; }

    public bool CanGoBack => Frame?.CanGoBack ?? false;
    public bool CanGoForward => Frame?.CanGoForward ?? false;
    public bool CanNavigate => Frame is not null;

    public Task GoBack() => WrapNavigation(Frame,
        null,
        async frame =>
        {
            var content = await Dispatcher.UIThread.InvokeAsync(() =>
            {
                frame.GoBack();
                return frame.Content;
            });

            GetContentViewModelType = content is null ? null : pageService.GetViewModelType(content.GetType());
            return true;
        },
        async content =>
        {
            var setViewModelTask = DefaultSetViewModel(GetContentViewModelType);
            await setViewModelTask(content).ConfigureAwait(false);
            await NavigatedToPreparationFunction(content).ConfigureAwait(false);
        });

    public Task GoForward() => WrapNavigation(Frame,
        null,
        async frame =>
        {
            var content = await Dispatcher.UIThread.InvokeAsync(() =>
            {
                frame.GoForward();
                return frame.Content;
            });

            GetContentViewModelType = content is null ? null : pageService.GetViewModelType(content.GetType());
            return true;
        },
        async content =>
        {
            var setViewModelTask = DefaultSetViewModel(GetContentViewModelType);
            await setViewModelTask(content).ConfigureAwait(false);
            await NavigatedToPreparationFunction(content).ConfigureAwait(false);
        });

    public void Initialize(object frame, bool ClearHistory = false)
    {
        Frame = frame as Frame;

        if (Frame is null)
        {
            return;
        }

        Frame.CacheSize = Frame.CacheSize > 10 ? 10 : Frame.CacheSize;

        if (!ClearHistory)
        {
            return;
        }

        Frame.Navigate(typeof(UserControl));
        ClearNavigationHistory();
    }

    public object? GetContentNavigationArgs =>
        Content is IPageWithViewModel { PageViewModel: IPageViewModel _viewModelBase }
            ? _viewModelBase.GetNavigationArgs().Result
            : null;

    public Type? GetContentViewModelType { get; private set; }

    public Type? GetBackViewModel
    {
        get
        {
            var type = Frame?.BackStack.FirstOrDefault()?.SourcePageType;
            return type is null ? null : pageService.GetViewModelType(type);
        }
    }

    public Type? GetForwardViewModel
    {
        get
        {
            var type = Frame?.ForwardStack.FirstOrDefault()?.SourcePageType;
            return type is null ? null : pageService.GetViewModelType(type);
        }
    }

    public void ClearNavigationHistory()
    {
        Frame?.BackStack.Clear();
        Frame?.ForwardStack.Clear();
    }

    public async Task UpdateUiLanguage()
    {
        await Frame.ClearHistory(HandleContentFunc);

        Task<bool> HandleContentFunc(object content)
        {
            if (content is not UserControl currentPage)
            {
                return Task.FromResult(true);
            }

            var navArg = currentPage is IPageWithViewModel viewModelPage
                ? viewModelPage.PageViewModel is IPageViewModel viewModelBase
                    ? viewModelBase.GetNavigationArgs()
                    : null
                : null;

            return Navigate(pageService.GetViewModelType(currentPage.GetType())!, navArg);
        }
    }

    public Task<bool> Navigate<TViewModel>() => Navigate<object>(typeof(TViewModel));

    public Task<bool> Navigate<TViewModel, T>(T? parameter = default, object? transitionInfo = null)
    {
        return NavigateInternal(ContentHandleFunc, typeof(TViewModel), parameter, transitionInfo);

        Task ContentHandleFunc(object content) => content is IPageWithViewModel<TViewModel> iPage
            ? TestHandleIPageWithViewModel(iPage)
            : Task.CompletedTask;
    }

    public Task<bool> Navigate<T>(Type viewModelType, T? parameter = default, object? transitionInfo = null) =>
        NavigateInternal(DefaultSetViewModel(viewModelType), viewModelType, parameter, transitionInfo);

    Func<object?, Task> DefaultSetViewModel(Type viewModelType) => content => content is IPageWithViewModel _iPage
        ? TestHandleIPageWithViewModel(_iPage, viewModelType)
        : Task.CompletedTask;

    private Task<bool> NavigateInternal<T>(Func<object, Task> contentHandleTask, Type viewModelType,
        T? parameter = default, object? transitionInfo = null) =>
        NavigateForFrame(Frame, contentHandleTask, viewModelType, parameter, transitionInfo);
    
    private Task<bool> NavigateForFrame<T>(Frame frame, Func<object, Task> setViewModelTask, Type viewModelType,
        T? parameter = default, object? transitionInfo = null) => WrapNavigation(frame,
        parameter,
        async navFrame =>
        {
            var target = pageService.GetPageType(viewModelType);

            if (await Dispatcher.UIThread.InvokeAsync(() => Content?.GetType()) == target)
            {
                return target is not null;
            }
            
            var result = await Dispatcher.UIThread.InvokeAsync(() =>
                navFrame.Navigate(target, parameter,
                    transitionInfo as NavigationTransitionInfo ?? new SuppressNavigationTransitionInfo()));
            
            GetContentViewModelType = viewModelType;
            return result;
        },
        async content =>
        {
            await setViewModelTask(content).ConfigureAwait(false);
            await NavigatedToPreparationFunction(content).ConfigureAwait(false);
        });

    private async Task<bool> WrapNavigation(Frame frame,
        object? parameter,
        Func<Frame, Task<bool>> navigateTask,
        Func<object, Task> navigatedToPreparationFunction)
    {
        var content = await Dispatcher.UIThread.InvokeAsync(() => frame.Content);
        await CheckAndHandleINavigatedFrom(content).ConfigureAwait(false);

        if (frame is null)
        {
            throw new InvalidOperationException("Navigation frame not initialized.");
        }

        var result = await navigateTask(frame).ConfigureAwait(false);
        content = await Dispatcher.UIThread.InvokeAsync(() =>
        {
            foreach (var cp in frame.GetVisualChildren().OfType<ContentPresenter>()
                         .Where(cp => cp.RenderTransform is not null))
            {
                cp.RenderTransform = null;
            }
            
            return frame.Content;
        });
        await navigatedToPreparationFunction(content).ConfigureAwait(false);
        _ = CheckAndHandleINavigatedTo(content, parameter);
        return result;
    }

    private async Task TestHandleIPageWithViewModel(IPageWithViewModel page, Type viewModelType)
    {
        var viewModel = await Dispatcher.UIThread.InvokeAsync(() => page.PageViewModel);
        if (viewModel is not null)
        {
            return;
        }

        var newViewModel = Ioc.Default.GetRequiredService(viewModelType);
        await page.SetViewModel(newViewModel).ConfigureAwait(false);
    }

    private async Task TestHandleIPageWithViewModel<TViewModel>(IPageWithViewModel<TViewModel> page)
    {
        var viewModel = await Dispatcher.UIThread.InvokeAsync(() => page.PageViewModel);
        if (viewModel is not null)
        {
            return;
        }

        var newViewModel = Ioc.Default.GetRequiredService<TViewModel>();
        await page.SetViewModelImpl(newViewModel).ConfigureAwait(false);
    }

    private async Task CheckAndHandleINavigatedFrom(object content)
    {
        if (Frame is null)
        {
            return;
        }

        var viewModel = await Dispatcher.UIThread.InvokeAsync(() =>
            content is IPageWithViewModel { PageViewModel: INavigatedFrom navigatedFrom } ? navigatedFrom : null);

        if (viewModel is not null)
        {
            await viewModel.OnNavigatedFrom().ConfigureAwait(false);
        }
    }
    private async Task CheckAndHandleINavigatedTo<T>(object content, T param)
    {
        if (Frame is null)
        {
            return;
        }

        var viewModel = await Dispatcher.UIThread.InvokeAsync(() =>
            content is IPageWithViewModel { PageViewModel: INavigatedToBase navigatedTo } ? navigatedTo : null);

        if (viewModel is not null)
        {
            await viewModel.OnNavigatedTo(param).ConfigureAwait(false);
        }
    }

    public Task<int> CreateNewViewAsync<TViewModel, T>(T? parameter = default) =>
        CreateNewViewAsync(typeof(TViewModel), parameter);

    public async Task<int> CreateNewViewAsync<T>(Type viewModelType, T? parameter = default)
    {
        if (TopLevel.GetTopLevel(Frame) is not Window topLevel)
        {
            return 0;
        }

        var newView = new Window();
        var shellView = new ShellView();

        var shellViewModel = Ioc.Default.GetRequiredService<ShellViewModel>();
        await shellView.SetViewModelImpl(shellViewModel).ConfigureAwait(false);

        var shellArgs = new ShellArgs(viewModelType, parameter);
        await shellViewModel.OnNavigatedTo(shellArgs).ConfigureAwait(false);

        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            newView.Content = shellView;
            newView.Activate();
            newView.Show(topLevel);
        });

        return 0;
    }

    public async Task CloseViewAsync()
    {
    }

    public void SetListDataItemForNextConnectedAnimation(object item)
    {
    }

    public async Task UpdateHistory(INavigationInstance source)
    {
        if (source is not NavigationService navService || navService.Frame is null)
        {
            return;
        }

        Frame.SetNavigationState(navService.Frame.GetNavigationState(), false);
    }
}