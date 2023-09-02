namespace DailyTracker.Domain.Repositories;

public sealed record class NoteAdditionalConfig(
    bool IncludeNotepoints = false,
    bool IncludeAll = false,
    bool GetNonChildrenOnly = false) : AdditionalConfig<NoteEntity>(IncludeAll, GetNonChildrenOnly);
