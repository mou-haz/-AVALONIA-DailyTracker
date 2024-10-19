using Avalonia.Metadata;
using DailyTracker.Base.Application.Utilities.Operation;

namespace DailyTracker.Controls;

public enum BusyContentSwitcherLoadingMode
{
    OnlyLoadingTemplate,
    LoadingTemplateCoveringContent,
}

public sealed class OperationBusyContentSwitcher : TemplatedControl
{
    //private ContentControl contentControl;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        //contentControl = e.NameScope.Find<ContentControl>("contentControl");
    
        //UpdateContentControlVisiblity();  
    }
    
    #region BaseOperation
    public IBaseOperation BaseOperation
    {
        get => GetValue(BaseOperationProperty);
        set => SetValue(BaseOperationProperty, value);
    }
    public static readonly StyledProperty<IBaseOperation> BaseOperationProperty =
        AvaloniaProperty.Register<OperationBusyContentSwitcher, IBaseOperation>(nameof(BaseOperation));

    /*
    private void OnBaseOperationChanged(object? oldValue, object? newValue)
    {
        if (oldValue is INotifyPropertyChanged old_inpc)
        {
            old_inpc.PropertyChanged -= WeakOperationListener.OnEvent;
        }

        if (newValue is INotifyPropertyChanged new_inpc)
        {
            new_inpc.PropertyChanged += WeakOperationListener.OnEvent;
        }
    }

    private WeakEventListener<OperationBusyContentSwitcher, object, PropertyChangedEventArgs>? _weakOperationListener;
    private WeakEventListener<OperationBusyContentSwitcher, object, PropertyChangedEventArgs> WeakOperationListener => _weakOperationListener ??= new WeakEventListener<OperationBusyContentSwitcher, object, PropertyChangedEventArgs>(this)
    {
        OnEventAction = (instance, sender, args) =>
        {
            if (args.PropertyName is not nameof(IBaseOperation.InProgress))
            {
                return;
            }

            instance.UpdateContentControlVisiblity();
        }
    };
    */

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
    
    // private void OnContentChanged()
    // {
    //     UpdateContentControlVisiblity();
    // }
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

    // private void OnLoadingModeChanged()
    // {
    //     UpdateContentControlVisiblity();
    // }
    #endregion

    /*
    private void UpdateContentControlVisiblity()
    {
        if (contentControl is null)
        {
            return;
        }

        var isThereContent = Content is not null;
        var isLoaded = BaseOperation?.InProgress == false;
        var isOverlayLoadMode = LoadingMode is BusyContentSwitcherLoadingMode.LoadingTemplateCoveringContent;

        contentControl.IsVisible = (isLoaded || isOverlayLoadMode) && isThereContent;
    }
    */
    
    /*protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == BaseOperationProperty)
        {
            OnBaseOperationChanged(change.OldValue, change.NewValue);
        }
        else if (change.Property == ContentProperty)
        {
            OnContentChanged();
        }
        else if (change.Property == LoadingModeProperty)
        {
            OnLoadingModeChanged();
        }
    }*/

    public static FuncMultiValueConverter<object, bool> ShouldContentBeVisible = new(
        args =>
        {
            var parameters = args.AsArray();
            if (parameters.Length < 3 || parameters[1] is not bool isLoaded ||
                parameters[2] is not BusyContentSwitcherLoadingMode loadingMode)
            {
                return false;
            }

            var isThereContent = parameters[0] is not null;
            var isOverlayLoadMode = loadingMode is BusyContentSwitcherLoadingMode.LoadingTemplateCoveringContent;

            return (isLoaded || isOverlayLoadMode) && isThereContent;
        });
}