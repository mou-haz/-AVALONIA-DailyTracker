using DailyTracker.Base.Application.CQRS.Commands;

namespace DailyTracker.Application.DomainOperations;

public sealed record OpenInNewWindowCommand(Type ViewModelType, object Parameter = null)
    : CommandBase;