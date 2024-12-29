using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Shortcut.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.ShortcutEntities;

namespace DailyTracker.Views;

public sealed partial class ShortcutView : DetailsPageWithAuxillarySupport<ShortcutModel, ShortcutEntity>
{
    public ShortcutView()
    {
        InitializeComponent();
    }
}