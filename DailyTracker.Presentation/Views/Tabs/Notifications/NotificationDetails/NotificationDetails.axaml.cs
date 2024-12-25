using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Notifications.Models.NotificationModel;
using DailyTracker.Application.Notifications.ViewModel.DetailsViewModel;
using DailyTracker.Domain.Entities.NotificationEntities;

namespace DailyTracker.Views;

public sealed partial class NotificationDetails : UserControl
{
    public NotificationDetails()
    {
        InitializeComponent();
    }

    public static FuncValueConverter<NotificationDetailsViewModel, Control> DetailsViewModelToAuxillaryPanelConverter =
        new(
            viewModel =>
            {
                if (viewModel is null)
                {
                    return null;
                }
                
                var auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<NotificationModel, NotificationEntity>>();
                
                auxillaryViewModel.UpdateUnitChannelId(viewModel.GetCommonMessageChannelId);

                _ = auxillaryViewModel.LoadAsync();

                return new AuxillaryPanel
                {
                    ViewModel = auxillaryViewModel
                };
            });
}