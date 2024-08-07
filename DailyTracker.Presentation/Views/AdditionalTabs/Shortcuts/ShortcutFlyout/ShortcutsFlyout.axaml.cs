using DailyTracker.Application.Shortcut.Shortcuts.ShortcutFlyoutViewModel;

namespace DailyTracker.Views;

public sealed partial class ShortcutsFlyout : Grid
{
    public ShortcutsFlyout()
    {
        ViewModel = Ioc.Default.GetService<ShortcutFlyoutViewModel>();

        InitializeComponent();
    }

    private async void OnLoading(FrameworkElement sender, object args)
    {
        ViewModel.Load();
        await ViewModel.LoadAsync().ConfigureAwait(false);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        ViewModel.Unload();

        Loading -= OnLoading;
        Unloaded -= OnUnloaded;
    }

    #region ViewModel
    public ShortcutFlyoutViewModel ViewModel
    {
        get => (ShortcutFlyoutViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ShortcutFlyoutViewModel), typeof(ShortcutsFlyout), new PropertyMetadata(null));
    #endregion

}
