using DailyTracker.Application.Shortcut.Shortcuts;

namespace DailyTracker.Views;

public sealed partial class ShortcutPage : Page, IPageWithViewModel<ShortcutViewModel>
{
    public ShortcutPage()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ShortcutViewModel ViewModel
    {
        get => (ShortcutViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ShortcutViewModel), typeof(ShortcutPage), new PropertyMetadata(null));

    #endregion

    public Task SetViewModelImpl(ShortcutViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public ShortcutViewModel PageViewModelImpl => ViewModel;
}
