using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class ShortcutEntityConfiguration : AuditableEntityConfiguration<ShortcutEntity>, IEntityTypeConfiguration<ShortcutEntity>
{
    internal const string ShortcutsTableName = "shortcuts";

    public override void Configure(EntityTypeBuilder<ShortcutEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(ShortcutsTableName);

        builder
            .HasMany(_ => _.Shortcuts)
            .WithOne(_ => _.Parent)
            .HasForeignKey(_ => _.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
           .HasOne(_ => _.Process)
           .WithMany(_ => _.Shortcuts)
           .HasForeignKey(_ => _.ProcessId)
           .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(_ => _.ProcessId);

        builder.HasIndex(_ => _.ParentId);

        builder
            .HasMany(_ => _.AccessHistory)
            .WithOne(_ => _.Shortcut)
            .HasForeignKey(_ => _.ShortcutId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
