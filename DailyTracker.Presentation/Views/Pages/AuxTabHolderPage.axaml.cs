// Copyright (c) Microsoft Corporation and Contributors.
// Licensed under the MIT License.

using Avalonia.Threading;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;

namespace DailyTracker.Views;
/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public partial class AuxTabHolderPage : UserControl, IPageWithViewModel<AuxTabsHolderViewModel>
{
    public AuxTabHolderPage()
    {
        InitializeComponent();
        //DataContext = Ioc.Default.GetService<AuxTabsHolderViewModel>();
    }

    public AuxTabsHolderViewModel PageViewModelImpl => DataContext as AuxTabsHolderViewModel;
    
    public Task SetViewModelImpl(AuxTabsHolderViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }
}