///PORTED FROM WINDOWS COMMUNITYTOOLKIT
namespace DailyTracker;

public class FontIconExtension : TextIconExtension
{
    /// <summary>
    /// Gets or sets the <see cref="string"/> value representing the icon to display.
    /// </summary>
    public string? Glyph { get; set; }

    /// <summary>
    /// Gets or sets the font family to use to display the icon. If <see langword="null"/>, "Segoe MDL2 Assets" will be used.
    /// </summary>
    public FontFamily? FontFamily { get; set; }

    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(Glyph);

        var fontIcon = new FontIcon
        {
            Glyph = Glyph,
            FontFamily = FontFamily ?? SymbolThemeFontFamily,
            FontWeight = FontWeight,
            FontStyle = FontStyle,
        };

        if (FontSize > 0)
        {
            fontIcon.FontSize = FontSize;
        }

        if (Foreground != null)
        {
            fontIcon.Foreground = new SolidColorBrush(Foreground.Value);
        }

        return fontIcon;
    }
}
