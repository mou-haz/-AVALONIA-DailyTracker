namespace DailyTracker.Domain.Entities.Validation;

public record CheckWalletNameValidity(string name) : IValidationRule
{
    public string Message => "please, choose a valid name";

    public bool BrokenWhen => string.IsNullOrWhiteSpace(name);
}

public record CheckWalletCreditValidity(double? credit) : IValidationRule
{
    public string Message => "please, choose a valid credit for wallet";

    public bool BrokenWhen => credit is null;
}
