namespace DailyTracker.Styles;

public static class ResourcesExtensions
{
    static ResourcesExtensions()
    {
        AttachedResourcesProperty.Changed.AddClassHandler<Control>(Callback);
    }

    public static ResourceDictionary GetAttachedResources(Control obj) =>
        (ResourceDictionary)obj.GetValue(AttachedResourcesProperty);

    public static void SetAttachedResources(Control obj, ResourceDictionary value)
    {
        obj.SetValue(AttachedResourcesProperty, value);
    }

    public static readonly AvaloniaProperty<ResourceDictionary> AttachedResourcesProperty =
        AvaloniaProperty.RegisterAttached<Control, ResourceDictionary>("AttachedResources",
            typeof(ResourcesExtensions));

    private static void Callback(Control control, AvaloniaPropertyChangedEventArgs args)
    {
        foreach (var resource in args.NewValue as ResourceDictionary)
        {
            control.Resources.TryAdd(resource.Key, resource.Value);
        }
    }
}