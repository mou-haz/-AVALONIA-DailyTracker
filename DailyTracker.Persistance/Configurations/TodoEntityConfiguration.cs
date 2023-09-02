using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class TodoEntityConfiguration : AuditableEntityConfiguration<TodoEntity>, IEntityTypeConfiguration<TodoEntity>
{
    internal const string TodosTableName = "todos";

    public override void Configure(EntityTypeBuilder<TodoEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TodosTableName);

        builder
            .HasMany(_ => _.Checkpoints)
            .WithOne(_ => _.Todo)
            .HasForeignKey(_ => _.TodoId);
    }
}