using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class WalletEntityConfiguration : AuditableEntityConfiguration<WalletEntity>, IEntityTypeConfiguration<WalletEntity>
{
    internal const string WalletsTableName = "wallets";

    public override void Configure(EntityTypeBuilder<WalletEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(WalletsTableName);

        builder
            .HasMany(_ => _.Finances)
            .WithOne(_ => _.Wallet)
            .HasForeignKey(_ => _.WalletId);
    }
}
