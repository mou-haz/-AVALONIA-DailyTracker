using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Domain;

public partial class NotepointEntity : BaseAuditableEntity, IHaveOne<NoteEntity>
{
    public NotepointEntity() { }

    private NotepointEntity(long note_id, string description, double value, DateTime datetime, long? id = null, DateTime? modifiedDate = null)
        : base(id, modifiedDate)
    {
        NoteId = note_id;
        Description = description;
        Value = value;
        Datetime = datetime;
    }

    public long NoteId { get; set; }
    
    [Display(Name = "الوصف")]
    public string Description { get; set; }
    
    [Display(Name = "القيمة")]
    public double Value { get; set; }

    [Display(Name = "التاريخ")]
    public DateTime Datetime { get; set; }
    
    public NoteEntity Note { get; set; }

    [Projectable]
    public long? GetParentId() => NoteId;

    long? IHaveOne<NoteEntity>.SetParentId(long? Id) => NoteId = Id.GetValueOrDefault();

    //long? IHaveOne<NoteEntity>.ParentId => NoteId;

    public override void Merge(BaseEntity source)
    {
        if (source is NotepointEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(NotepointEntity source)
    {
        if (source != null)
        {
            UpdateId(source.Id);
            NoteId = source.NoteId;
            Description = source.Description;
            Datetime = source.Datetime;
            Value = source.Value;
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is NotepointEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(NotepointEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            NoteId = Extensions.NonNullUpdate(NoteId, source.NoteId);
            Description = Extensions.NonNullUpdate(Description, source.Description);
            Datetime = Extensions.NonNullUpdate(Datetime, source.Datetime);
            Value = Extensions.NonNullUpdate(Value, source.Value);
        }
    }

    public static NotepointEntity Create(long noteId, string description, double value, DateTime datetime)
    {
        return new NotepointEntity(noteId, description, value, datetime);
    }

    public override bool Equals(object obj)
    {
        return obj is NotepointEntity _toCompare
               && Id == _toCompare.Id
               && NoteId == _toCompare.NoteId
               && Datetime.NearlyEquals(_toCompare.Datetime)
               && Value == _toCompare.Value
               && Description == _toCompare.Description;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
