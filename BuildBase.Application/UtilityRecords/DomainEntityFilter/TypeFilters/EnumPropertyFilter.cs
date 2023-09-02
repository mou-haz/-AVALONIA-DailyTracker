namespace DailyTracker.Base.Application;

public sealed class EnumPropertyFilter : IPropertyFilter
{
    public List<MethodWithDisplayName> PropertyFilterFunctions => new() { new MethodWithDisplayName("يساوي", new EqualsMethod()) };
}
