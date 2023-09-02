using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal class AuditableEntityConfiguration<T> : BaseEntityConfiguration<T> where T : class,IBaseAuditableEntity
{
    public override void Configure(EntityTypeBuilder<T> builder)
    {
        base.Configure(builder);

        builder.Property(_ => _.LastModified)
            .IsRequired();
    }
}
