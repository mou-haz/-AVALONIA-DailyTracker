using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class NotificationEntityConfiguration : AuditableEntityConfiguration<NotificationEntity>, IEntityTypeConfiguration<NotificationEntity>
{
    internal const string NotificationsTableName = "notifications";

    public override void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(NotificationsTableName);
    }
}
