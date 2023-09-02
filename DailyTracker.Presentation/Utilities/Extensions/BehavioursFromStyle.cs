// COPYRIGHT FROM https://stackoverflow.com/a/29808226 ON 12/2/2022
using Avalonia.Markup.Xaml.Templates;

namespace DailyTracker.Styles;

public static class AttachedBehaviorsEx
{
    static AttachedBehaviorsEx()
    {
        AttachedBehaviorsProperty.Changed.Subscribe(Callback);
    }

    public static DataTemplate GetAttachedBehaviors(AvaloniaObject obj)
    {
        return (DataTemplate)obj.GetValue(AttachedBehaviorsProperty);
    }

    public static void SetAttachedBehaviors(AvaloniaObject obj, DataTemplate value)
    {
        obj.SetValue(AttachedBehaviorsProperty, value);
    }

    public static readonly AvaloniaProperty<DataTemplate> AttachedBehaviorsProperty = AvaloniaProperty.RegisterAttached<Control, DataTemplate>("AttachedBehaviors",typeof(AttachedBehaviorsEx));

    private static void Callback(AvaloniaPropertyChangedEventArgs<DataTemplate> propertyChangedEventArgs)
    {
        if (propertyChangedEventArgs is null)
        {
            return;
        }

        Interaction.SetBehaviors(propertyChangedEventArgs.Sender, GetBehaviorCollection());

        BehaviorCollection GetBehaviorCollection()
        {
            if (propertyChangedEventArgs.NewValue.Value is not DataTemplate template)
            {
                return null;
            }

            var collection = template.Content switch
            {
                var a when a is BehaviorCollection _collection => _collection,
                var a when a is Behavior behavior => new BehaviorCollection { behavior },
                _ => throw new Exception($"AttachedBehaviors should be a BehaviorCollection or an IBehavior."),
            };

            return collection;
        }
    }
}