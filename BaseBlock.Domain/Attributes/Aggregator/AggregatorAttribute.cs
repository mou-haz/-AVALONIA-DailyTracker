namespace DailyTracker.Base.Domain;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class AggregatorAttribute : Attribute
{
    public AggregateTypes aggregateTypes { get; }

    internal static readonly AggregatorAttribute Default = new(AggregateTypes.Count);

    public AggregatorAttribute(AggregateTypes type)
    {
        aggregateTypes = type;
    }
}