using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Shortcut.Models.ShortcutModel;
using DailyTracker.Application.Shortcut.Shortcuts.ShortcutDetailsViewModel;
using DailyTracker.Domain;

namespace DailyTracker.Views;

public sealed partial class ShortcutDetails : UserControl
{
    public ShortcutDetails()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ShortcutDetailsViewModel ViewModel
    {
        get => (ShortcutDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ShortcutDetailsViewModel), typeof(ShortcutDetails), new PropertyMetadata(null));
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

    private static GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<ShortcutModel, ShortcutEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(ViewModel.GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}