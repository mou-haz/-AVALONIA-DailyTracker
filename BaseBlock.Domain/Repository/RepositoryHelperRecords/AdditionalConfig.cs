namespace DailyTracker.Base.Domain.Repository;
public record AdditionalConfig<TEntity>(bool IncludeAllChildren = false, bool GetNonChildrenOnly = false);
