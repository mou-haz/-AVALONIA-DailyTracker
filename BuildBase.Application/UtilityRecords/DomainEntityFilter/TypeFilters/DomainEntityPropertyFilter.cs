namespace DailyTracker.Base.Application;

public sealed class DomainEntityPropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions => new(0);
}