namespace DailyTracker.Base.Application;

public sealed class IntPropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions => (this as IPropertyFilter).GetBaseFunctions();
}
