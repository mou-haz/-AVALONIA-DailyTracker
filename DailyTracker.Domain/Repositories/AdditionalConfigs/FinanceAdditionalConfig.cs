namespace DailyTracker.Domain.Repositories;

public sealed record class FinanceAdditionalConfig(
    bool IncludeWallet = false,
    bool IncludeAll = false,
    bool GetNonChildrenOnly = false) : AdditionalConfig<FinanceEntity>(IncludeAll, GetNonChildrenOnly);
