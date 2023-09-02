using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class FinanceEntityConfiguration : AuditableEntityConfiguration<FinanceEntity>, IEntityTypeConfiguration<FinanceEntity>
{
    internal const string FinancesTableName = "finances";

    public override void Configure(EntityTypeBuilder<FinanceEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(FinancesTableName);

        builder
            .HasOne(_ => _.TransferWallet)
            .WithMany(_ => _.TransferFinances)
            .HasForeignKey(_ => _.TransferWalletId);

        builder
            .Navigation(_ => _.TransferWallet)
            .AutoInclude();
    }
}
