using DailyTracker.Application.Todos.ViewModels;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Application.UtilityRecords;

namespace DailyTracker.Views;

public sealed partial class TodoPage : Page, IPageWithViewModel<TodoViewModel>
{
    public TodoPage()
    {
        InitializeComponent();

        //TOOD: using behaviors doesn't work, they seem to be unloaded when page unload and only load after event is actually fired
        var weakLoadedListener = new WeakEventListener<TodoPage, object, RoutedEventArgs>(this)
        {
            OnEventAction = async (instance, sender, args) =>
            {
                await instance.ViewModel.ViewIsRequestedCommand.TryExecuteAsync().ConfigureAwait(false);
            },

            OnDetachAction = (listener) => Loaded -= listener.OnEvent
        };

        Loaded += weakLoadedListener.OnEvent;
    }

    #region ViewModel
    public TodoViewModel ViewModel
    {
        get => (TodoViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoViewModel), typeof(TodoPage), new PropertyMetadata(null));
    #endregion

    public TodoViewModel PageViewModelImpl => ViewModel;

    public Task SetViewModelImpl(TodoViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }
}