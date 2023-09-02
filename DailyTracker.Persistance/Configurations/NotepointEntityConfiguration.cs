using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class NotepointEntityConfiguration : AuditableEntityConfiguration<NotepointEntity>, IEntityTypeConfiguration<NotepointEntity>
{
    internal const string NotepointsTableName = "notepoints";

    public override void Configure(EntityTypeBuilder<NotepointEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(NotepointsTableName);
    }
}
