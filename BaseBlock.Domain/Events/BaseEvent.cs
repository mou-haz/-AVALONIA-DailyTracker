using MediatR;

namespace DailyTracker.Base.Domain.Common;

public interface IDomainEvent
{
    string Description { get; }
    DateTimeOffset OccurredOn { get; }
}

public abstract record BaseDomainEvent(string Description,DateTimeOffset OccurredOn) : INotification,IDomainEvent;