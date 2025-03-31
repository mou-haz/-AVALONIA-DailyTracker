namespace DailyTracker.Controls;

public class LabelValueItem : TemplatedControl
{
    #region Label

    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public static readonly StyledProperty<string> LabelProperty = AvaloniaProperty
        .Register<LabelValueItem, string>(nameof(Label));

    #endregion

    #region Value

    public object Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly StyledProperty<object> ValueProperty = AvaloniaProperty
        .Register<LabelValueItem, object>(nameof(Value));

    #endregion

    #region NeedLineBreak

    public object NeedLineBreak
    {
        get => GetValue(NeedLineBreakProperty);
        set => SetValue(NeedLineBreakProperty, value);
    }

    public static readonly StyledProperty<object> NeedLineBreakProperty = AvaloniaProperty
        .Register<LabelValueItem, object>(nameof(NeedLineBreak), true);

    #endregion
}