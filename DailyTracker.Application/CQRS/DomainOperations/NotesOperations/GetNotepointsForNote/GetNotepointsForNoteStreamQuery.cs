namespace DailyTracker.Application.DomainOperations;

internal sealed record GetNotepointsForNoteStreamQuery(long NoteId) : IStreamRequest<NotepointEntity>;