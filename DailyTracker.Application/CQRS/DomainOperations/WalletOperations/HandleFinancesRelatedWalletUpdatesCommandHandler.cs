namespace DailyTracker.Application.DomainOperations;

internal sealed class HandleFinancesRelatedWalletUpdatesCommandHandler : ICommandHandler<HandleFinancesRelatedWalletUpdatesCommand>
{
    private readonly IEntityRepository<WalletEntity> _entityRepository;
    private readonly IMessenger _messenger;

    public HandleFinancesRelatedWalletUpdatesCommandHandler(IEntityRepository<WalletEntity> entityRepository, IMessenger messenger) =>
        (_entityRepository, _messenger) = (entityRepository, messenger);

    public async Task Handle(HandleFinancesRelatedWalletUpdatesCommand request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);

        var invertFactor = request.Invert ? -1 : 1;

        var walletGroupsLookup = request.FinanceEntities
            .GroupBy(_ => _.WalletId)
            .ToLookup(_ => _.Key, _ => _.Select(_ => _.AdjustedPaid).Sum() * invertFactor);

        var transferWalletGroupsLookup = request.FinanceEntities
            .Where(_ => _.TransferWalletId is not null)
            .GroupBy(_ => _.TransferWalletId.Value)
            .ToLookup(_ => _.Key, _ => _.Select(_ => _.AdjustedPaid).Sum() * invertFactor * -1);

        var combinedWalletsChanges = walletGroupsLookup.Concat(transferWalletGroupsLookup);

        foreach (var walletChangePair in combinedWalletsChanges)
        {
            await UpdateFinanceWallet(walletChangePair.Key, walletChangePair.Sum(), cancellationToken)
                .ConfigureAwait(false);
        }

        _messenger.Send(new EntitiesUpdateMessage<WalletEntity>(this, null));
    }

    private void CheckCommandParams(HandleFinancesRelatedWalletUpdatesCommand request)
    {
        Guard.IsNotNull(request.FinanceEntities);
    }

    private async Task UpdateFinanceWallet(long walletId, double ToAddChange,CancellationToken cancellationToken)
    {
        await _entityRepository.Update(
            new BaseRequestConfig<WalletEntity>(Where: _ => _.Id == walletId),
            new PropertyCallExpressions<WalletEntity>().AddPropertyCall(_ => _.Credit, _ => _.Credit + ToAddChange),
            cancellationToken)
            .ConfigureAwait(false);
    }
}

// Can use triggers
/* problem is with using CTE inside the trigger for now
 CREATE TRIGGER insert_finances_update_walletcredit
AFTER INSERT ON finances
BEGIN
 UPDATE wallets Set Credit = Credit + (SELECT Case when new.Type = 1 then new.Paid Else new.Paid * -1 END) Where id = new.WalletId
 UPDATE wallets Set Credit = Credit - (SELECT Case when new.Type = 1 then new.Paid Else new.Paid * -1 END) Where id = new.TransferWalletId
END

CREATE TRIGGER update_finances_update_walletcredit
AFTER Update ON finances (SELECT FinanceWalletTriggersEnabled from appstates LIMIT 1) = 1 
BEGIN
 With AdjustedChange As ((SELECT Case when new.Type = 1 then new.Paid Else new.Paid * -1 END));
 With OldAdjustedChange As ((SELECT Case when old.Type = 1 then old.Paid * -1 Else old.Paid END));
 
 UPDATE wallets Set Credit = Credit + OldAdjustedChange Where id = old.WalletId
 UPDATE wallets Set Credit = Credit - AdjustedChange Where id = new.WalletId
 UPDATE wallets Set Credit = Credit - OldAdjustedChange Where id = old.TransferWalletId
 UPDATE wallets Set Credit = Credit + AdjustedChange Where id = new.TransferWalletId
END

CREATE TRIGGER delete_finances_update_walletcredit
AFTER DELETE ON finances (SELECT FinanceWalletTriggersEnabled from appstates LIMIT 1) = 1 
BEGIN
 With OldAdjustedChange As ((SELECT Case when old.Type = 1 then old.Paid * -1 Else old.Paid END));
 
 UPDATE wallets Set Credit = Credit - OldAdjustedChange Where id = old.WalletId
 UPDATE wallets Set Credit = Credit + OldAdjustedChange Where id = old.TransferWalletId
END

 */