using Avalonia.Interactivity;
using DailyTracker.Application.Finances.ViewModels;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Application.UtilityRecords;

namespace DailyTracker.Views;

public sealed partial class FinancePage : UserControl, IPageWithViewModel<FinanceViewModel>
{
    public FinancePage()
    {
        InitializeComponent();
        
        var weakLoadedListener = new WeakEventListener<FinancePage, object, RoutedEventArgs>(this)
        {
            OnEventAction = async (instance, sender, args) =>
            {
                await instance.PageViewModelImpl.ViewIsRequestedCommand.TryExecuteAsync().ConfigureAwait(false);
            },

            OnDetachAction = (listener) => Loaded -= listener.OnEvent
        };

        Loaded += weakLoadedListener.OnEvent;
    }

    public FinanceViewModel PageViewModelImpl => DataContext as FinanceViewModel;

    public Task SetViewModelImpl(FinanceViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}