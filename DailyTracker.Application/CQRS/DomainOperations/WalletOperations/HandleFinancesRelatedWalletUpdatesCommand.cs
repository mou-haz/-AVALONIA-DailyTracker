namespace DailyTracker.Application.DomainOperations;
/// <summary>
/// Command for handling related wallet changes for finance operations
/// </summary>
/// <param name="FinanceEntities"></param>
/// <param name="Invert"> used to indicate whether the changes are a reversal of adjusted paid like in cases of deleting</param>
internal sealed record HandleFinancesRelatedWalletUpdatesCommand(IEnumerable<FinanceEntity> FinanceEntities, bool Invert = false) : CommandBase;