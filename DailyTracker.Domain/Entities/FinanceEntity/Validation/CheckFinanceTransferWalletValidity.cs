namespace DailyTracker.Domain.Entities.Validation;

public record CheckFinanceTransferWalletValidity(WalletEntity TransferWallet, FinanceType FinanceType) : IValidationRule
{
    public string Message => "please, choose a valid wallet as related entity for transfer operation";

    public bool BrokenWhen => FinanceType == FinanceType.Transfer && TransferWallet is null;
}
