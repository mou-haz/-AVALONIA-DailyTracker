// Copyright (c) Microsoft Corporation and Contributors.
// Licensed under the MIT License.

using Avalonia.Threading;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;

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
}