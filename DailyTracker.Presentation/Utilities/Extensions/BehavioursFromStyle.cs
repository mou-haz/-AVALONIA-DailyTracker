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

    public static readonly AvaloniaProperty<ITemplate> AttachedBehaviorsProperty =
        AvaloniaProperty.RegisterAttached<Control, ITemplate>("AttachedBehaviors", typeof(AttachedBehaviorsEx));

    private static void Callback(AvaloniaPropertyChangedEventArgs<ITemplate> propertyChangedEventArgs)
    {
        if (propertyChangedEventArgs is null)
        {
            return;
        }

        Interaction.SetBehaviors(propertyChangedEventArgs.Sender, GetBehaviorCollection());

        BehaviorCollection GetBehaviorCollection()
        {
            if (propertyChangedEventArgs.NewValue.Value is not { } template)
            {
                return null;
            }

            var content = template.Build();
            var collection = content switch
            {
                BehaviorCollection _collection => _collection,
                Behavior behavior => [behavior],
                _ => throw new Exception("AttachedBehaviors should be a BehaviorCollection or an IBehavior."),
            };

            return collection;
        }
    }
}