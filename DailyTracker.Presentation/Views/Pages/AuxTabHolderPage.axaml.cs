// Copyright (c) Microsoft Corporation and Contributors.
// Licensed under the MIT License.

namespace DailyTracker.Views;
/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public partial class AuxTabHolderPage : UserControl, IPageWithViewModel
{
    public AuxTabHolderPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<AuxTabsHolderViewModel>();
    }

    public object PageViewModel => DataContext;
}