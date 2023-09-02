namespace DailyTracker.Domain.Entities.Validation;

public record CheckFinanceRelatedentityValidity(string relatedEntity,FinanceType financeType) : IValidationRule
{
    public string Message => "please, choose a valid name for relatedentity";

    public bool BrokenWhen => financeType != FinanceType.Transfer && string.IsNullOrWhiteSpace(relatedEntity);
}
