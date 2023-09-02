namespace DailyTracker.Base.Infrastructure.UnitOfWorks.DomainEventsDispatching;

public interface IDomainEventsProvider
{
    void AddDomainEvent(IDomainEvent domainEvent);

    IReadOnlyCollection<IDomainEvent> GetAllDomainEvents();

    void ClearAllDomainEvents();
}
