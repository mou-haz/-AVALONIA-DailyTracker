namespace DailyTracker.Base.Application;

public interface IPropertyFilter
{
    List<MethodWithDisplayName> GetBaseFunctions() => new()
    {
        new MethodWithDisplayName("يساوي", new EqualsMethod()),
        new MethodWithDisplayName ("أكبر من", new GreaterThanMethod()),
        new MethodWithDisplayName ("أكبر من أو يساوي", new GreaterThanOrEqualsMethod()),
        new MethodWithDisplayName ("أقل من", new LessThanMethod()),
        new MethodWithDisplayName ("أقل من أو يساوي", new LessThanOrEqualsMethod())
    };

    List<MethodWithDisplayName> PropertyFilterFunctions { get; }

    List<MethodWithDisplayName> PropertyExtensions => null;
}