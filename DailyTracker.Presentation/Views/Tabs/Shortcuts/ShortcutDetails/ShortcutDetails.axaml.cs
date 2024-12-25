using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Shortcut.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.ShortcutEntities;

namespace DailyTracker.Views;

public sealed partial class ShortcutDetails : UserControl
{
    public ShortcutDetails()
    {
        InitializeComponent();
    }

    public static FuncValueConverter<ShortcutDetailsViewModel, Control> DetailsViewModelToAuxillaryPanelConverter =
        new(
            viewModel =>
            {
                if (viewModel is null)
                {
                    return null;
                }

                var auxillaryViewModel =
                    Ioc.Default.GetService<GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity>>();

                auxillaryViewModel.UpdateUnitChannelId(viewModel.GetCommonMessageChannelId);

                _ = auxillaryViewModel.LoadAsync();

                return new AuxillaryPanel
                {
                    ViewModel = auxillaryViewModel
                };
            });
}