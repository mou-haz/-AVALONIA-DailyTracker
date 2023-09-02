namespace DailyTracker.Application.DomainOperations;

internal sealed record GetCheckpointsForTodoStreamQuery(long TodoId) : IStreamRequest<CheckpointEntity>;