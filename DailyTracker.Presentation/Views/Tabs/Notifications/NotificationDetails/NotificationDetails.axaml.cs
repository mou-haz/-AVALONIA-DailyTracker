using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Notifications.Models.NotificationModel;
using DailyTracker.Application.Notifications.ViewModel.DetailsViewModel;
using DailyTracker.Domain.Entities.NotificationEntity;

namespace DailyTracker.Views;

public sealed partial class NotificationDetails : UserControl
{
    public NotificationDetails()
    {
        InitializeComponent();
    }

    public async void OnShowAuxillary(object sender, RoutedEventArgs e)
    {
        if (sender is not Control button)
        {
            return;
        }

        _auxillaryFlyout ??= new Flyout()
        {
            Content = new AuxillaryPanel()
            {
                ViewModel = await GetViewModelAsync()
            }
        };

        _auxillaryFlyout.ShowAt(button, true);

    }

    private Flyout? _auxillaryFlyout = null;

    private static GenericAuxillaryViewModel<NotificationModel, NotificationEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<NotificationModel, NotificationEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<NotificationModel, NotificationEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(((NotificationDetailsViewModel)DataContext).GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}