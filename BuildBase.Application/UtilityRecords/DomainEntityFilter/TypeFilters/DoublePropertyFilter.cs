namespace DailyTracker.Base.Application;

public sealed class DoublePropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions => (this as IPropertyFilter).GetBaseFunctions();
}
