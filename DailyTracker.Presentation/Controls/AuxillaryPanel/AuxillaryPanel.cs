using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModels;
using DailyTracker.Base.Application.Extensions.Commands;
using DailyTracker.Base.Domain.Common.EventListener;

namespace DailyTracker.Controls;

public sealed class AuxillaryPanel : TemplatedControl
{
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Loaded += WeakLoadedListener.OnEvent;
    }

    ~AuxillaryPanel()
    {
        Loaded -= WeakLoadedListener.OnEvent;
    }

    private WeakEventListener<AuxillaryPanel, object?, RoutedEventArgs>? _weakLoadedListener;

    private WeakEventListener<AuxillaryPanel, object?, RoutedEventArgs> WeakLoadedListener => _weakLoadedListener ??=
        new(this)
        {
            OnEventAction = async void (instance, _, _) =>
            {
                if (instance.ViewModel is null)
                {
                    return;
                }

                await instance.ViewModel.ViewIsRequestedCommand.TryExecuteAsync().ConfigureAwait(false);
            },
            OnDetachAction = (listener) => Loaded -= listener.OnEvent
        };

    #region ViewModel

    public BaseAuxillaryViewModel? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<BaseAuxillaryViewModel?> ViewModelProperty = AvaloniaProperty.Register
        <AuxillaryPanel, BaseAuxillaryViewModel?>(nameof(ViewModel));

    #endregion
}