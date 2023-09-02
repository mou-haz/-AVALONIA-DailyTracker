namespace DailyTracker.Base.Infrastructure.UnitOfWorks.DomainEventsDispatching;

public class DomainEventsProvider : IDomainEventsProvider
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearAllDomainEvents()
    {
        _domainEvents.Clear();
    }

    public IReadOnlyCollection<IDomainEvent> GetAllDomainEvents()
    {
        return _domainEvents.AsReadOnly();
    }
}
