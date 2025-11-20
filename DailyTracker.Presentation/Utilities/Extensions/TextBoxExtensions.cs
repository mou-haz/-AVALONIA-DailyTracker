namespace DailyTracker;

public static class TextBoxExtensions
{
    // 🟢 Text property (binds two-way to TextBox.Text)
    public static readonly AttachedProperty<string> TextProperty =
        AvaloniaProperty.RegisterAttached<TextBox, string>(
            "Text", typeof(TextBoxExtensions), string.Empty);

    public static string GetText(TextBox obj) => obj.GetValue(TextProperty);
    public static void SetText(TextBox obj, string value)
    {
        obj.SetValue(TextProperty, value);
        OnTextChanged(obj);
    }
    
    // 🟢 Highlighting text
    public static readonly AttachedProperty<string> HighlightingTextProperty =
        AvaloniaProperty.RegisterAttached<TextBox, string>(
            "HighlightingText", typeof(TextBoxExtensions), string.Empty);

    public static string GetHighlightingText(TextBox obj) => obj.GetValue(HighlightingTextProperty);
    public static void SetHighlightingText(TextBox obj, string value)
    {
        obj.SetValue(HighlightingTextProperty, value);
        OnHighlightingTextChanged(obj);
    }
    
    // 🟢 Highlight colors
    public static readonly AttachedProperty<Color> HighlightBackgroundProperty =
        AvaloniaProperty.RegisterAttached<TextBox, Color>(
            "HighlightBackground", typeof(TextBoxExtensions), Colors.Yellow);

    public static Color GetHighlightBackground(TextBox obj) => obj.GetValue(HighlightBackgroundProperty);
    public static void SetHighlightBackground(TextBox obj, Color value) => obj.SetValue(HighlightBackgroundProperty, value);

    public static readonly AttachedProperty<Color> HighlightForegroundProperty =
        AvaloniaProperty.RegisterAttached<TextBox, Color>(
            "HighlightForeground", typeof(TextBoxExtensions), Colors.Black);

    public static Color GetHighlightForeground(TextBox obj) => obj.GetValue(HighlightForegroundProperty);
    public static void SetHighlightForeground(TextBox obj, Color value) => obj.SetValue(HighlightForegroundProperty, value);


    // 🔄 Property change handlers
    private static void OnTextChanged(TextBox tb)
    {
        RefreshHighlighting(tb);
    }

    private static void OnHighlightingTextChanged(TextBox tb)
    {
        RefreshHighlighting(tb);
    }

    // ✨ Highlight logic
    private static void RefreshHighlighting(TextBox tb)
    {
        var highlight = GetHighlightingText(tb);
        if (string.IsNullOrWhiteSpace(highlight))
            return;

        // Plain TextBox fallback: no built-in formatting, but you could emulate via selection
        // or visually indicate match count, etc.
        // HighlightTextInEditor(tb, highlight,
        //     GetHighlightBackground(tb),
        //     GetHighlightForeground(tb));
    }
    
    /*
    // 💡 Optional: Works if using AvaloniaEdit
    private static void HighlightTextInEditor(TextBox editor, string term, Color bg, Color fg)
    {
        editor.TextArea.TextView.LineTransformers.Clear();

        if (string.IsNullOrWhiteSpace(term))
            return;

        editor.TextArea.TextView.LineTransformers.Add(new SearchHighlightTransformer(term, bg, fg));
        editor.TextArea.TextView.Redraw();
    }
    
    // 🖍️ Custom text transformer for AvaloniaEdit
    private class SearchHighlightTransformer : DocumentColorizingTransformer
    {
        private readonly string _term;
        private readonly SolidColorBrush _bg;
        private readonly SolidColorBrush _fg;

        public SearchHighlightTransformer(string term, Color bg, Color fg)
        {
            _term = term;
            _bg = new SolidColorBrush(bg);
            _fg = new SolidColorBrush(fg);
        }

        protected override void ColorizeLine(DocumentLine line)
        {
            var text = CurrentContext.Document.GetText(line);
            int start = 0;
            while ((start = text.IndexOf(_term, start, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                ChangeLinePart(line.Offset + start, line.Offset + start + _term.Length, element =>
                {
                    element.TextRunProperties.BackgroundBrush = _bg;
                    element.TextRunProperties.ForegroundBrush = _fg;
                });
                start += _term.Length;
            }
        }
    }*/
}