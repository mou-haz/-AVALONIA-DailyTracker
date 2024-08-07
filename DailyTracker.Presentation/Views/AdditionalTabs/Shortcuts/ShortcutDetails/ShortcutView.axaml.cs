using DailyTracker.Application.Shortcut.Shortcuts.ShortcutDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class ShortcutView : Page, IPageWithViewModel<ShortcutDetailsViewModel>
{
    public ShortcutView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ShortcutDetailsViewModel ViewModel
    {
        get => (ShortcutDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ShortcutDetailsViewModel), typeof(ShortcutView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationListContentGrid", detailsSection);
    }

    public Task SetViewModelImpl(ShortcutDetailsViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public ShortcutDetailsViewModel PageViewModelImpl => ViewModel;
}
