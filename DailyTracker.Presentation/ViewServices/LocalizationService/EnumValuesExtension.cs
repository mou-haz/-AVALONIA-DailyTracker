namespace DailyTracker;

public sealed class EnumValuesExtension : MarkupExtension
{
    public EnumValuesExtension()
    {
        
    }
    
    public Type? Type { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider) => Enum.GetValues(Type);
}