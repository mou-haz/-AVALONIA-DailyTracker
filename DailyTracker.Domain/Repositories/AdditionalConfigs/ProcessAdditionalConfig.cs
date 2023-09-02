namespace DailyTracker.Domain.Repositories;

public sealed record class ProcessAdditionalConfig(
    ShortcutInclusionConfig ShortcutInclusionConfig = ShortcutInclusionConfig.NotInclude,
    bool IncludeShortcutsChildren = false, 
    bool IncludeShortcutsAccess = false,
    bool IncludeAll = false, 
    bool GetNonChildrenOnly = false) : AdditionalConfig<ProcessEntity>(IncludeAll, GetNonChildrenOnly);
