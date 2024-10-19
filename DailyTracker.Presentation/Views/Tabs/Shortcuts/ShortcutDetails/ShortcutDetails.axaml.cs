using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Shortcut.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.ShortcutEntity;

namespace DailyTracker.Views;

public sealed partial class ShortcutDetails : UserControl
{
    public ShortcutDetails()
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

    private static GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(((ShortcutDetailsViewModel)DataContext).GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}