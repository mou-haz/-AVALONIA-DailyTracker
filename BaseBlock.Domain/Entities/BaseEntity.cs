namespace DailyTracker.Base.Domain.Entities;

/// <summary>
/// Base class for entity in the domain layer.
/// </summary>
public abstract class BaseEntity : IBaseEntity
{
    /// <summary>
    /// Constructor to assign Id on creation
    /// </summary>
    public BaseEntity(long? id = null)
    {
        UpdateId(id);
    }

    public long Id
    {
        get; /*private*/ set;
    }

    public virtual void UpdateId(long? id = null)
    {
        Id = id ?? Extensions.GetRandomUniqueLong();
    }

    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Occurred domain events.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Add domain event to the collection of domain events for current entity.
    /// </summary>
    /// <param name="domainEvent">Occurred domain event.</param>
    /// <exception cref="ArgumentNullException">The domain event must not be empty.</exception>
    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// removing domain event from collection of domain events of current entity
    /// </summary>
    /// <param name="domainEvent">To remove domain event</param>
    public void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    /// <summary>
    /// Clear list of domain events for current entity object.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    /// <summary>
    /// Checks business rule for Entity.
    /// </summary>
    /// <param name="rule">Business rule to check.</param>
    /// <exception cref="ValidationRuleException">Exception can be thrown on invalid business rule.</exception>
    protected static void CheckRule(IValidationRule rule)
    {
        if (rule.BrokenWhen)
        {
            throw new ValidationRuleException(rule);
        }
    }

    /// <summary>
    /// Merging data to this entity from provided entity
    /// </summary>
    /// <param name="entity">entity to get values from , should be of same type and not null</param>
    public abstract void Merge(BaseEntity entity);
    /// <summary>
    /// similar to merge, but if model already had value for certain field it won't be updated
    /// </summary>
    /// <param name="entity"></param>
    public abstract void NonEmptyMerge(BaseEntity entity);

    public override int GetHashCode() => Id.GetHashCode();
}