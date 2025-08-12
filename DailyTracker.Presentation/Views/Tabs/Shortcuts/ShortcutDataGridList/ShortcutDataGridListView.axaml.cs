using DailyTracker.MVVM.Process.ProcessModels;
using DailyTracker.MVVM.Shortcut.ViewModels.List;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class ShortcutDataGridListView : UserControl, IPageWithViewModel<ShortcutDataGridListViewModel>
{
    public ShortcutDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(ShortcutDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public ShortcutDataGridListViewModel PageViewModelImpl => DataContext as ShortcutDataGridListViewModel;

    public static FuncMultiValueConverter<object, string?> GetProcessName => new(
        args =>
        {
            var argArray = args.AsArray();
            if (argArray.Length < 2 || argArray[0] is not IList<ProcessModel> suggestedProcesses ||
                argArray[1] is not long processId)
            {
                return string.Empty;
            }

            return suggestedProcesses.FirstOrDefault(process => process.Id == processId)?.Name;
        });
}