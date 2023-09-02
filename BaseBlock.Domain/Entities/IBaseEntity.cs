namespace DailyTracker.Base.Domain.Entities;

public interface IBaseEntity
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    long Id { get; }

    void UpdateId(long? id = null);
    void AddDomainEvent(IDomainEvent domainEvent);
    void ClearDomainEvents();
    void Merge(BaseEntity entity);
    void NonEmptyMerge(BaseEntity entity);
    void RemoveDomainEvent(IDomainEvent domainEvent);
}