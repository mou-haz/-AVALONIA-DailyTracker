namespace DailyTracker.Controls;
public class SymbolButton : Button
{
    #region Symbol
    public Symbol Symbol
    {
        get => GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }
    public static readonly StyledProperty<Symbol> SymbolProperty = AvaloniaProperty.Register<SymbolButton, Symbol>(nameof(Symbol));
    #endregion
}