using Avalonia.Interactivity;
using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Application.UtilityRecords;

namespace DailyTracker.Controls;

public sealed partial class AuxillaryPanel : UserControl
{
    public AuxillaryPanel()
    {
        InitializeComponent();

        var weakLoadedListener = new WeakEventListener<AuxillaryPanel, object, RoutedEventArgs>(this)
        {
            OnEventAction = async (instance, sender, args) =>
            {
                await instance.ViewModel.ViewIsRequestedCommand.TryExecuteAsync().ConfigureAwait(false);
            },

            OnDetachAction = (listener) => Loaded -= listener.OnEvent
        };

        Loaded += weakLoadedListener.OnEvent;
    }

    #region ViewModel
    public BaseAuxillaryViewModel ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<BaseAuxillaryViewModel> ViewModelProperty = AvaloniaProperty.Register
        <AuxillaryPanel, BaseAuxillaryViewModel>(nameof(ViewModel));

    #endregion
}
