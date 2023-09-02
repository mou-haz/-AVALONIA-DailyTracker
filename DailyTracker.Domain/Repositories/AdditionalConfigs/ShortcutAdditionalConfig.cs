namespace DailyTracker.Domain.Repositories;

public sealed record class ShortcutAdditionalConfig(
    bool GetAsTree = true,
    bool IncludeProcess = false,
    bool IncludeAccess = false,
    bool IncludeChildren = false,
    bool IncludeChildrenCount  = false,
    bool IncludeAll = false, bool GetNonChildrenOnly = false) : AdditionalConfig<ShortcutEntity>(IncludeAll, GetNonChildrenOnly);