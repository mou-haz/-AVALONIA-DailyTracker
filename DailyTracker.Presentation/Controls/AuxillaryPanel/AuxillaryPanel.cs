using System.Diagnostics.CodeAnalysis;
using DailyTracker.MVVM.Base.ViewModels.QuickInfo;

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

    [field: AllowNull, MaybeNull]
    private WeakEventListener<AuxillaryPanel, object?, RoutedEventArgs> WeakLoadedListener => field ??=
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

    public BaseQuickInfoViewModel? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<BaseQuickInfoViewModel?> ViewModelProperty = AvaloniaProperty.Register
        <AuxillaryPanel, BaseQuickInfoViewModel?>(nameof(ViewModel));

    #endregion
}