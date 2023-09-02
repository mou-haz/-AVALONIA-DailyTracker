namespace DailyTracker.Base.Application;

public sealed class EnumerablePropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions => new(0);
}