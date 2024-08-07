using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Notifications.NotificationModel;
using DailyTracker.Application.Notifications.ViewModel.NotificationDetailsViewModel;
using DailyTracker.Domain;

namespace DailyTracker.Views;

public sealed partial class NotificationDetails : UserControl
{
    public NotificationDetails()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NotificationDetailsViewModel ViewModel
    {
        get => (NotificationDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NotificationDetailsViewModel), typeof(NotificationDetails), new PropertyMetadata(null));
    #endregion

    public async void OnShowAuxillary(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement button)
        {
            auxillaryFlyout ??= new Flyout()
            {
                Content = new AuxillayPanel()
                {
                    ViewModel = await GetViewModelAsync()
                }
            };

            auxillaryFlyout.ShowAt(button, new FlyoutShowOptions()
            {
                Placement = FlyoutPlacementMode.LeftEdgeAlignedTop,
            });
        }
    }

    private Flyout auxillaryFlyout = null;

    private static GenericAuxillaryViewModel<NotificationModel, NotificationEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<NotificationModel, NotificationEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<NotificationModel, NotificationEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(ViewModel.GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}