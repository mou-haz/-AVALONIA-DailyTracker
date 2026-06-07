using DailyTracker.Base.Domain.Common.Collections.Observable;
using DailyTracker.MVVM.Base.ViewModels.Tabs;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public abstract partial class TabHolderPage : UserControl, IPageWithViewModel<TabHolderBaseViewModel>
{
    public TabHolderPage()
    {
        InitializeComponent();
    }

    public TabHolderBaseViewModel PageViewModelImpl => DataContext as TabHolderBaseViewModel;

    public Task SetViewModelImpl(TabHolderBaseViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public static FuncMultiValueConverter<object, ObservableRangedCollection<Control?>> TabItemsConverter = new(args =>
        args is not [ObservableRangedCollection<BaseTabViewModel> tabViewModels, IDataTemplate tabTemplate]
            ? []
            : tabViewModels.ToMappingCollection<BaseTabViewModel, Control?>(viewModel =>
            {
                var control = tabTemplate.Build(null);
                control?.DataContext = viewModel;
                return control;
            }));
}