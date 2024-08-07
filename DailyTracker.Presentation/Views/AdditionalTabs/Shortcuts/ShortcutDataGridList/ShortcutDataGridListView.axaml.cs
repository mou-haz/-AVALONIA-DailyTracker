using DailyTracker.Application.Shortcut.Shortcuts.ShortcutListViewModel;

namespace DailyTracker.Views;

public sealed partial class ShortcutDataGridListView : Page, IPageWithViewModel<ShortcutDataGridListViewModel>
{
    public ShortcutDataGridListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ShortcutDataGridListViewModel ViewModel
    {
        get => (ShortcutDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ShortcutDataGridListViewModel), typeof(ShortcutDataGridListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    public Task SetViewModelImpl(ShortcutDataGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public ShortcutDataGridListViewModel PageViewModelImpl => ViewModel;
}
