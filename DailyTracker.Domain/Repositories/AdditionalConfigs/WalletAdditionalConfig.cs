namespace DailyTracker.Domain.Repositories;

public sealed record class WalletAdditionalConfig(
    bool IncludeFinances = false,
    bool IncludeAll = false,
    bool GetNonChildrenOnly = false) : AdditionalConfig<WalletEntity>(IncludeAll, GetNonChildrenOnly);
