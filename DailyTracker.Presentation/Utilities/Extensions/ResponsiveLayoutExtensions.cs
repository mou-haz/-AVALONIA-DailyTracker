using DailyTracker.Presentation.Utilities;

namespace DailyTracker;

public static class ResponsiveLayoutExtensions
{
    private static bool lastIsMini;
    private static Size lastSize = new Size();

    public static void UpdateAll(bool isMini, Size size)
    {
        lock (_lock)
        {
            lastIsMini = isMini;
            lastSize = size;

            foreach (var wr in _layouts.ToArray())
            {
                if (!wr.TryGetTarget(out var layout))
                {
                    continue;
                }

                layout.Respond(isMini, size);
            }
        }
    }
    
    private static readonly List<WeakReference<IResponsiveLayout>> _layouts = new();
    private static readonly Lock _lock = new();
    
    static ResponsiveLayoutExtensions()
    {
        IsEnabledProperty.Changed.AddClassHandler<Control>((c, e) =>
        {
            if (e.NewValue is true)
            {
                Register(c);
            }
            else
            {
                Unregister(c);
            }
        });
    }
    
    private static void Register(Control control)
    {
        if (control is not IResponsiveLayout layout)
        {
            return;
        }

        lock (_lock)
        {
            layout.Respond(lastIsMini, lastSize);
            _layouts.Add(new WeakReference<IResponsiveLayout>(layout));
        }
    }
    
    private static void Unregister(Control control)
    {
        lock (_lock)
        {
            _layouts.RemoveAll(wr => !wr.TryGetTarget(out var target) ||
                                     ReferenceEquals(target, control));
        }
    }
    
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>(
            "IsEnabled",
            typeof(ResponsiveLayoutExtensions));

    public static bool GetIsEnabled(Control control) => control.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(Control control, bool value) =>
        control.SetValue(IsEnabledProperty, value);
}