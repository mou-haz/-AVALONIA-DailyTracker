namespace DailyTracker;

/// <summary>
/// An abstract <see cref="MarkupExtension"/> which to produce text-based icons.
/// </summary>
public abstract class TextIconExtension : MarkupExtension
{
    /// <summary>
    /// Gets or sets the size of the icon to display.
    /// </summary>
    public double FontSize { get; set; } = 18;

    [ThreadStatic]
    private static FontFamily? symbolThemeFontFamily;

    /// <summary>
    /// Gets the reusable "Segoe MDL2 Assets" <see cref="FontFamily"/> instance.
    /// </summary>
    protected static FontFamily SymbolThemeFontFamily
    {
        //get => symbolThemeFontFamily ??= new FontFamily("Segoe MDL2 Custom Assets");
        get => symbolThemeFontFamily ??= new FontFamily("Segoe MDL2 Assets");
    }

    /// <summary>
    /// Gets or sets the thickness of the icon glyph.
    /// </summary>
    public FontWeight FontWeight { get; set; } = FontWeight.Normal;

    /// <summary>
    /// Gets or sets the font style for the icon glyph.
    /// </summary>
    public FontStyle FontStyle { get; set; } = FontStyle.Normal;

    /// <summary>
    /// Gets or sets the foreground <see cref="Brush"/> for the icon.
    /// </summary>
    public Color? Foreground { get; set; }
}