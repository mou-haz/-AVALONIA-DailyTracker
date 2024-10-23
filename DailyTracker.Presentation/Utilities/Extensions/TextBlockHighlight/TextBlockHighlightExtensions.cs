namespace DailyTracker.Styles;

public static class TextBlockHightlighExtensions
{
    // HighlightingText attached property
    public static readonly AttachedProperty<string> HighlightingTextProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, string>(
            "HighlightingText", typeof(TextBlockHightlighExtensions), string.Empty);

    public static string GetHighlightingText(TextBlock obj) => obj.GetValue(HighlightingTextProperty);

    public static void SetHighlightingText(TextBlock obj, string value)
    {
        obj.SetValue(HighlightingTextProperty, value);
        var helper = GetHighlightHelper(obj);
        helper.HighlightingText = value;
    }

    // TextHighlightBackground attached property
    public static readonly AttachedProperty<IBrush> TextHighlightBackgroundProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, IBrush>(
            "TextHighlightBackground", typeof(TextBlockHightlighExtensions), new SolidColorBrush(Colors.Yellow));

    public static IBrush GetTextHighlightBackground(TextBlock obj) => obj.GetValue(TextHighlightBackgroundProperty);

    public static void SetTextHighlightBackground(TextBlock obj, IBrush value)
    {
        obj.SetValue(TextHighlightBackgroundProperty, value);
        var helper = GetHighlightHelper(obj);
        helper.HighlightBackground = value;
    }

    // TextHighlightForeground attached property
    public static readonly AttachedProperty<IBrush> TextHighlightForegroundProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, IBrush>(
            "TextHighlightForeground", typeof(TextBlockHightlighExtensions), new SolidColorBrush(Colors.Black));

    public static IBrush GetTextHighlightForeground(TextBlock obj) => obj.GetValue(TextHighlightForegroundProperty);

    public static void SetTextHighlightForeground(TextBlock obj, IBrush value)
    {
        obj.SetValue(TextHighlightForegroundProperty, value);
        var helper = GetHighlightHelper(obj);
        helper.HighlightForeground = value;
    }

    // IsTextHighlightingEnabled attached property
    public static readonly AttachedProperty<bool> IsTextHighlightingEnabledProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, bool>(
            "IsTextHighlightingEnabled", typeof(TextBlockHightlighExtensions), true);

    public static bool GetIsTextHighlightingEnabled(TextBlock obj) => obj.GetValue(IsTextHighlightingEnabledProperty);

    public static void SetIsTextHighlightingEnabled(TextBlock obj, bool value) =>
        obj.SetValue(IsTextHighlightingEnabledProperty, value);

    // IsTextHighlightingCaseSensitive attached property
    public static readonly AttachedProperty<bool> IsTextHighlightingCaseSensitiveProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, bool>(
            "IsTextHighlightingCaseSensitive", typeof(TextBlockHightlighExtensions), false);

    public static bool GetIsTextHighlightingCaseSensitive(TextBlock obj) =>
        obj.GetValue(IsTextHighlightingCaseSensitiveProperty);

    public static void SetIsTextHighlightingCaseSensitive(TextBlock obj, bool value)
    {
        obj.SetValue(IsTextHighlightingCaseSensitiveProperty, value);
        var helper = GetHighlightHelper(obj);
        helper.IsHightlightingCaseSenstive = value;
    }

    // IsVisibilityAffected attached property
    public static readonly AttachedProperty<bool> IsVisibilityAffectedProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, bool>(
            "IsVisibilityAffected", typeof(TextBlockHightlighExtensions), true);

    public static bool GetIsVisibilityAffected(TextBlock obj) => obj.GetValue(IsVisibilityAffectedProperty);

    public static void SetIsVisibilityAffected(TextBlock obj, bool value)
    {
        obj.SetValue(IsVisibilityAffectedProperty, value);
        var helper = GetHighlightHelper(obj);
        helper.IsVisiblityAffected = value;
    }

    private static readonly AttachedProperty<TextBlockHighlightHelper> HighlightHelperProperty =
        AvaloniaProperty.RegisterAttached<TextBlock, TextBlockHighlightHelper>(
            "HighlightHelper", typeof(TextBlockHightlighExtensions));

    private static TextBlockHighlightHelper GetHighlightHelper(TextBlock obj)
    {
        var _currentValue = obj.GetValue(HighlightHelperProperty);

        if (_currentValue is not null)
        {
            return _currentValue;
        }

        _currentValue = new(obj);
        SetHighlightHelper(obj, _currentValue);

        return _currentValue;
    }

    private static void SetHighlightHelper(TextBlock obj, TextBlockHighlightHelper value) =>
        obj.SetValue(HighlightHelperProperty, value);
}