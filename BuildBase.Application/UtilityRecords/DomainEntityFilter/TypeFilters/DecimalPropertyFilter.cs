namespace DailyTracker.Base.Application;

public sealed class DecimalPropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions => (this as IPropertyFilter).GetBaseFunctions();
}
