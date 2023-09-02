namespace DailyTracker.Base.Application;

public sealed class DatetimePropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions => (this as IPropertyFilter).GetBaseFunctions();
}
