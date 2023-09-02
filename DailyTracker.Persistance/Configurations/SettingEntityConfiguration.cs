using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class SettingEntityConfiguration : AuditableEntityConfiguration<SettingsEntity>, IEntityTypeConfiguration<SettingsEntity>
{
    internal const string SettingsTableName = "settings";

    public override void Configure(EntityTypeBuilder<SettingsEntity> builder)
    {
        base.Configure(builder);

        builder.Property(_ => _.SerialNumber)
            .IsRequired();

        builder.HasIndex(e => e.SerialNumber)
            .IsUnique();

        builder.ToTable(SettingsTableName);
    }
}
