using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class CheckpointEntityConfiguration : AuditableEntityConfiguration<CheckpointEntity> ,IEntityTypeConfiguration<CheckpointEntity>
{
    internal const string CheckpointsTableName = "checkpoints";

    public override void Configure(EntityTypeBuilder<CheckpointEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(CheckpointsTableName);

        builder.Property(_ => _.Name)
            .IsRequired();

        builder.Property(_ => _.CheckpointStartdate)
            .IsRequired();
    }
}
