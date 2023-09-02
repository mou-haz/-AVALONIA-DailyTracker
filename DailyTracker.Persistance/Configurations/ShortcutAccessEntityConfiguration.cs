using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class ShortcutAccessEntityConfiguration : BaseEntityConfiguration<ShortcutAccessEntity>, IEntityTypeConfiguration<ShortcutAccessEntity>
{
    internal const string ShortcutaccessTableName = "shortcutsaccesshistory";

    public override void Configure(EntityTypeBuilder<ShortcutAccessEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(ShortcutaccessTableName);
    }
}
