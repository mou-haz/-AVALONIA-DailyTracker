using DailyTracker.Base.Application.Extensions.Commands;

namespace DailyTracker;

public static class ControlExtensions
{
    static ControlExtensions()
    {
        DoubleTappedCommandProperty.Changed.AddClassHandler<InputElement>(OnDoubleTappedCommandChanged);
    }

    private static void OnDoubleTappedCommandChanged(InputElement element, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.NewValue is ICommand)
        {
            element.DoubleTapped += OnControlDoubleTapped;
        }
        else
        {
            element.DoubleTapped -= OnControlDoubleTapped;
        }
    }

    private static void OnControlDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not InputElement element)
        {
            return;
        }

        var command = GetDoubleTappedCommand(element);
        command.TryExecute(element.DataContext);
    }

    public static readonly StyledProperty<ICommand> DoubleTappedCommandProperty =
        AvaloniaProperty.RegisterAttached<InputElement, ICommand>(
            "DoubleTappedCommand",
            typeof(ControlExtensions));

    public static ICommand GetDoubleTappedCommand(InputElement item) =>
        item.GetValue(DoubleTappedCommandProperty);

    public static void SetDoubleTappedCommand(InputElement item, ICommand value) =>
        item.SetValue(DoubleTappedCommandProperty, value);
}