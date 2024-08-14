namespace DailyTracker;

public sealed class SymbolIconExtension : MarkupExtension
{
    public SymbolIconExtension()
    {
    }
    
    public SymbolIconExtension(Symbol symbol) => Symbol = symbol;

    [ConstructorArgument("symbol")]
    public Symbol Symbol { get; set; }

    public double FontSize { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var symbolIcon = new SymbolIcon { Symbol = Symbol };

        if (FontSize > 0)
        {
            symbolIcon.FontSize = FontSize;
        }

        return symbolIcon;
    }
}