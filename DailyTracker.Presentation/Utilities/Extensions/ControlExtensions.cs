namespace DailyTracker;

public static class ControlsExtensions
{
    static ControlsExtensions()
    {
        DoubleTappedCommandProperty.Changed.AddClassHandler<InputElement>(OnDoubleTappedCommandChanged);
        EnableBorderThicknessProperty.Changed.AddClassHandler<AvaloniaObject>(OnEnableBorderThicknessChanged);
        LoadedCommandProperty.Changed.AddClassHandler<AvaloniaObject>(OnLoadedCommandChanged);
    }
    
    #region CustomBorderThickness

    public static Thickness GetEnabledBorderThickness(AvaloniaObject source) =>
        source.GetValue(EnabledBorderThicknessProperty);

    public static void SetEnabledBorderThickness(AvaloniaObject source, Thickness value) =>
        source.SetValue(EnabledBorderThicknessProperty, value);

    public static readonly AttachedProperty<Thickness> EnabledBorderThicknessProperty =
        AvaloniaProperty.RegisterAttached<Border, Thickness>(
            "EnabledBorderThickness",
            typeof(ControlsExtensions));

    public static Thickness GetDisabledBorderThickness(AvaloniaObject source) =>
        source.GetValue(DisabledBorderThicknessProperty);

    public static void SetDisabledBorderThickness(AvaloniaObject source, Thickness value) =>
        source.SetValue(DisabledBorderThicknessProperty, value);

    public static readonly AttachedProperty<Thickness> DisabledBorderThicknessProperty =
        AvaloniaProperty.RegisterAttached<Border, Thickness>(
            "DisabledBorderThickness",
            typeof(ControlsExtensions));

    public static bool GetEnableBorderThickness(AvaloniaObject source) =>
        source.GetValue(EnableBorderThicknessProperty);

    public static void SetEnableBorderThickness(AvaloniaObject source, bool value) =>
        source.SetValue(EnableBorderThicknessProperty, value);

    public static readonly AttachedProperty<bool> EnableBorderThicknessProperty =
        AvaloniaProperty.RegisterAttached<Border, bool>(
            "EnableBorderThickness",
            typeof(ControlsExtensions));

    private static void OnEnableBorderThicknessChanged(AvaloniaObject d, AvaloniaPropertyChangedEventArgs e)
    {
        if (d is not Border control)
        {
            return;
        }

        control.BorderThickness =
            e.NewValue is true ? GetEnabledBorderThickness(control) : GetDisabledBorderThickness(control);
    }

    #endregion
    public static object? GetLoadedCommandArgument(AvaloniaObject source) =>
        source.GetValue(LoadedCommandArgumentProperty);

    public static void SetLoadedCommandArgument(AvaloniaObject source, object? value) =>
        source.SetValue(LoadedCommandArgumentProperty, value);

    public static readonly AttachedProperty<object?> LoadedCommandArgumentProperty =
        AvaloniaProperty.RegisterAttached<Control, object?>(
            "LoadedCommandArgument",
            typeof(ControlsExtensions));

    public static ICommand? GetLoadedCommand(AvaloniaObject source) =>
        source.GetValue(LoadedCommandProperty);

    public static void SetLoadedCommand(AvaloniaObject source, ICommand? value) =>
        source.SetValue(LoadedCommandProperty, value);

    public static readonly AttachedProperty<ICommand?> LoadedCommandProperty =
        AvaloniaProperty.RegisterAttached<Control, ICommand?>(
            "LoadedCommand",
            typeof(ControlsExtensions));

    private static void OnLoadedCommandChanged(AvaloniaObject d, AvaloniaPropertyChangedEventArgs e)
    {
        if (d is not Control element || e.NewValue is not ICommand command)
        {
            return;
        }

        if (element.IsLoaded)
        {
            command.TryExecute(GetLoadedCommandArgument(element));
        }
        else
        {
            element.Loaded += OnCallLoadedCommand;
        }
    }

    private static void OnCallLoadedCommand(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control control)
        {
            return;
        }

        GetLoadedCommand(control)?.TryExecute(GetLoadedCommandArgument(control));
        control.Loaded -= OnCallLoadedCommand;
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
    
    #region ValueChangeTag
    public static object? GetValueChangeTag(Control source) => source.GetValue(ValueChangeTagProperty);

    public static void SetValueChangeTag(Control source, object? value) =>
        source.SetValue(ValueChangeTagProperty, value);

    public static readonly StyledProperty<object?> ValueChangeTagProperty =
        AvaloniaProperty.RegisterAttached<Control, object?>(
            "ValueChangeTag",
            typeof(ControlsExtensions));

    #endregion
}