using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DailyTracker.Persistance.Configurations;
internal sealed class NoteEntityConfiguration : AuditableEntityConfiguration<NoteEntity>, IEntityTypeConfiguration<NoteEntity>
{
    internal const string NotesTableName = "notes";

    public override void Configure(EntityTypeBuilder<NoteEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(NotesTableName);

        builder
            .HasMany(_ => _.Notepoints)
            .WithOne(_ => _.Note)
            .HasForeignKey(_ => _.NoteId);

        builder.Ignore(_ => _.Note);
    }
}
