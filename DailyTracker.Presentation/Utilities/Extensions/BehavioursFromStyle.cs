// COPYRIGHT FROM https://stackoverflow.com/a/29808226 ON 12/2/2022

using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.Templates;
using Avalonia.Styling;

namespace DailyTracker.Styles;

public static class AttachedBehaviorsEx
{
    static AttachedBehaviorsEx()
    {
        AttachedBehaviorsProperty.Changed.Subscribe(Callback);
    }

    public static ITemplate GetAttachedBehaviors(AvaloniaObject obj) =>
        (ITemplate)obj.GetValue(AttachedBehaviorsProperty);

    public static void SetAttachedBehaviors(AvaloniaObject obj, ITemplate value)
    {
        obj.SetValue(AttachedBehaviorsProperty, value);
    }

    public static readonly AvaloniaProperty<DataTemplate> AttachedBehaviorsProperty =
        AvaloniaProperty.RegisterAttached<Control, DataTemplate>("AttachedBehaviors", typeof(AttachedBehaviorsEx));

    private static void Callback(AvaloniaPropertyChangedEventArgs<DataTemplate> propertyChangedEventArgs)
    {
        if (propertyChangedEventArgs is null)
        {
            return;
        }

        Interaction.SetBehaviors(propertyChangedEventArgs.Sender, GetBehaviorCollection());

        BehaviorCollection GetBehaviorCollection()
        {
            if (propertyChangedEventArgs.NewValue.Value is not ITemplate template)
            {
                return null;
            }

            var content = template.Build();
            var collection = content switch
            {
                var a when a is BehaviorCollection _collection => _collection,
                var a when a is Behavior behavior => new BehaviorCollection { behavior },
                _ => throw new Exception("AttachedBehaviors should be a BehaviorCollection or an IBehavior."),
            };

            return collection;
        }
    }
}