namespace DailyTracker.Domain.Entities.Validation;

public record CheckFinanceTypeNotNull(FinanceType financeType) : IValidationRule
{
    public string Message => "Type can't be null";

    public bool BrokenWhen => financeType is null;
}
