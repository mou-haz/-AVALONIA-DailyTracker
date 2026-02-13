using Avalonia.Metadata;
using FluentAvalonia.UI.Controls;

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
    public Color? Foreground { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var symbolIcon = new SymbolIcon { Symbol = Symbol };

        if (FontSize > 0)
        {
            symbolIcon.FontSize = FontSize;
        }

        if (Foreground is not null)
        {
            symbolIcon.Foreground = new SolidColorBrush()
            {
                Color = Foreground.Value
            };
        }
        
        return symbolIcon;
    }
}