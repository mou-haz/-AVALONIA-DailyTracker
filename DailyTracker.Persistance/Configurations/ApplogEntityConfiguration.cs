using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class ApplogEntityConfiguration : AuditableEntityConfiguration<ApplogEntity>, IEntityTypeConfiguration<ApplogEntity>
{
    internal const string ApplogsTableName = "applogs";

    public override void Configure(EntityTypeBuilder<ApplogEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(ApplogsTableName);

        builder.Property(_ => _.Datetime)
            .IsRequired();

        builder.Property(_ => _.Operation)
            .IsRequired();

        builder.Property(_ => _.Message) 
            .IsRequired();
    }
}