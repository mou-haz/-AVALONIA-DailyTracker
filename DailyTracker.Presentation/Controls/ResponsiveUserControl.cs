using DailyTracker.Presentation.Utilities;

namespace DailyTracker.Controls;

public class ResponsiveUserControl : UserControl, IResponsiveLayout
{
    static ResponsiveUserControl()
    {
        LayoutStateProperty.Changed.Subscribe(OnLayoutStateChanged);
    }

    public LayoutState? LayoutState
    {
        get => GetValue(LayoutStateProperty);
        set => SetValue(LayoutStateProperty, value);
    }

    public static readonly StyledProperty<LayoutState?> LayoutStateProperty =
        AvaloniaProperty.Register<ResponsiveUserControl, LayoutState?>(nameof(LayoutState));

    private static void OnLayoutStateChanged(AvaloniaPropertyChangedEventArgs<LayoutState?> e)
    {
        if (e.Sender is not ResponsiveUserControl view)
        {
            return;
        }

        e.OldValue.Value?.PropertyChanged -= view.LayoutStateWeakListener.OnEvent;
        e.NewValue.Value?.PropertyChanged += view.LayoutStateWeakListener.OnEvent;
        
        view.Respond();
    }

    private WeakEventListener<ResponsiveUserControl, object?, PropertyChangedEventArgs> LayoutStateWeakListener =>
        field ??= new(this)
        {
            OnEventAction = (instance, _, _) =>
            {
                instance.Respond();
            },

            OnDetachAction = listener => LayoutState?.PropertyChanged -= listener.OnEvent
        };
    
    public void Respond()
    {
        if (LayoutState is null)
        {
            return;
        }

        Respond(LayoutState.IsMini, LayoutState.LastSize);
    }

    protected bool IsMini;
    public void Respond(bool isMini, Size newSize)
    {
        if (isMini == IsMini)
        {
            return;
        }
        
        if (IsLoaded)
        {
            RespondImpl(isMini, newSize);
            IsMini = isMini;
        }
        else
        {
            Loaded -= RespondOnLoad;
            Loaded += RespondOnLoad;
        }
    }

    private void RespondOnLoad(object? sender, RoutedEventArgs e)
    {
        Respond();
        Loaded -= RespondOnLoad;
    }

    protected virtual void RespondImpl(bool isMini, Size newSize)
    {
    }
}