using DailyTracker.Application.Notifications.ViewModel.NotificationFlyoutViewModel;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Views;

public sealed partial class NotificationsFlyout : Grid
{
    public NotificationsFlyout()
    {
        ViewModel = Ioc.Default.GetService<NotificationFlyoutViewModel>();

        InitializeComponent();
    }

    private async void OnLoading(FrameworkElement sender, object args)
    {
        ViewModel.Load();
        await ViewModel.RefreshCommand.TryExecuteAsync().ConfigureAwait(false);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        ViewModel.Unload();

        Loading -= OnLoading;
        Unloaded -= OnUnloaded;
    }
    #region ViewModel
    public NotificationFlyoutViewModel ViewModel
    {
        get => (NotificationFlyoutViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NotificationFlyoutViewModel), typeof(NotificationsFlyout), new PropertyMetadata(null));
    #endregion

}
