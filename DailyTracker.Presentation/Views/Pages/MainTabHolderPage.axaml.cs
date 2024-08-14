// Copyright (c) Microsoft Corporation and Contributors.
// Licensed under the MIT License.

using Avalonia.Threading;
using DailyTracker.Application.Common.CommonViewModels.GenericTabViewModel;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public partial class MainTabHolderPage : UserControl, IPageWithViewModel<MainTabsHolderViewModel>
{
    public MainTabHolderPage()
    {
        InitializeComponent();
        //DataContext = Ioc.Default.GetService<MainTabsHolderViewModel>();
    }

    public MainTabsHolderViewModel PageViewModelImpl => DataContext as MainTabsHolderViewModel;
    
    public Task SetViewModelImpl(MainTabsHolderViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }

    private async void MainFrameLoaded(object? sender, RoutedEventArgs e)
    {
        Debug.WriteLine("main Frame Loaded");

        if (sender is IDataContextProvider { DataContext: BaseTabViewModel vm })
        {
            await vm.InitializeNavigationCommand.TryExecuteAsync(sender);
        }
    }
}