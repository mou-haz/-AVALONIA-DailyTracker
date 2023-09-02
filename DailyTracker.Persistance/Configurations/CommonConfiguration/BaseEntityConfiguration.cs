using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal class BaseEntityConfiguration<T> where T : class,IBaseEntity
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(_ => _.Id);

        builder.HasIndex(_ => _.Id)
            .IsUnique();

        builder.Property(_ => _.Id)
            .ValueGeneratedNever()
            .IsRequired();
    }
}
