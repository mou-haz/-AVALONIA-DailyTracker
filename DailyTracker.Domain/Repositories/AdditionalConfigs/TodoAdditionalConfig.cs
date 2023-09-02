namespace DailyTracker.Domain.Repositories;

public sealed record class TodoAdditionalConfig(
    bool IncludeCheckpoints = false,
    bool IncludeAll = false, 
    bool GetNonChildrenOnly = false) : AdditionalConfig<TodoEntity>(IncludeAll, GetNonChildrenOnly);
