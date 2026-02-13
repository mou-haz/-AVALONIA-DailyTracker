using DailyTracker.Domain.Entities.Shortcuts;
using DailyTracker.MVVM.Shortcut.Models;

namespace DailyTracker.Views;

public sealed partial class ShortcutView : DetailsPageWithAuxillarySupport<ShortcutModel, ShortcutEntity>
{
    public ShortcutView()
    {
        InitializeComponent();
    }
}