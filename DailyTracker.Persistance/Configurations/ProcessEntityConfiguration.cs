using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class ProcessEntityConfiguration : AuditableEntityConfiguration<ProcessEntity>, IEntityTypeConfiguration<ProcessEntity>
{
    internal const string ProcessesTableName = "processes";

    public override void Configure(EntityTypeBuilder<ProcessEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(ProcessesTableName);

        builder.HasMany(_ => _.Shortcuts)
            .WithOne(_ => _.Process)
            .HasForeignKey(_ => _.ProcessId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
