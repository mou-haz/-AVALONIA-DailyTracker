using Avalonia.Metadata;
using DailyTracker.MVVM.Base.Operation;

namespace DailyTracker.Controls;

public sealed class OperationBusyContentSwitcher : TemplatedControl
{
    #region BaseOperation

    public IObservableOperation? BaseOperation
    {
        get => GetValue(BaseOperationProperty);
        set => SetValue(BaseOperationProperty, value);
    }

    public static readonly StyledProperty<IObservableOperation?> BaseOperationProperty =
        AvaloniaProperty.Register<OperationBusyContentSwitcher, IObservableOperation?>(nameof(BaseOperation));

    #endregion

    #region LoadingControl

    public LoadingControlBase LoadingControl
    {
        get => GetValue(LoadingControlProperty);
        set => SetValue(LoadingControlProperty, value);
    }

    public static readonly StyledProperty<LoadingControlBase> LoadingControlProperty =
        AvaloniaProperty.Register<OperationBusyContentSwitcher, LoadingControlBase>(nameof(LoadingControl));

    #endregion

    #region Content

    [Content]
    public object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public static readonly StyledProperty<object> ContentProperty =
        AvaloniaProperty.Register<OperationBusyContentSwitcher, object>(nameof(Content));

    #endregion

    #region LoadingMode

    public BusyContentSwitcherLoadingMode LoadingMode
    {
        get => GetValue(LoadingModeProperty);
        set => SetValue(LoadingModeProperty, value);
    }

    public static readonly StyledProperty<BusyContentSwitcherLoadingMode> LoadingModeProperty =
        AvaloniaProperty.Register<OperationBusyContentSwitcher, BusyContentSwitcherLoadingMode>(nameof(LoadingMode),
            BusyContentSwitcherLoadingMode.LoadingTemplateCoveringContent);

    #endregion

    public static FuncMultiValueConverter<object, bool> ShouldContentBeVisible = new(
        args =>
        {
            var parameters = args.AsArray();
            if (parameters.Length < 3 ||
                parameters[2] is not BusyContentSwitcherLoadingMode loadingMode)
            {
                return true;
            }

            var isLoaded = (parameters[1] as bool?) != true;
            var isThereContent = parameters[0] is not null;
            var isOverlayLoadMode = loadingMode is BusyContentSwitcherLoadingMode.LoadingTemplateCoveringContent;

            return (isLoaded || isOverlayLoadMode) && isThereContent;
        });
}