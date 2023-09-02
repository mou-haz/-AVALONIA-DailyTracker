using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Domain;

public partial class NoteEntity : BaseAuditableEntity,IHaveMany<NotepointEntity>
{
    public NoteEntity() { }

    private NoteEntity(string title, string note, byte[] blobNote, ICollection<NotepointEntity> notepoints,long? id = null,DateTime? lastModified = null)
        : base(id, lastModified)
    {
        Title = title;
        Note = note;
        BlobNote = blobNote;
        Notepoints = notepoints;
    }

    public override void UpdateId(long? id = null)
    {
        base.UpdateId(id);

        foreach (var _notepoint in Notepoints)
        {
            _notepoint.NoteId = Id;
        }
    }

    [Display(Name = "العنوان")]
    public string Title { get; set; }

    public string Note { get; set; }

    public byte[] BlobNote { get; set; }

    private ICollection<NotepointEntity> _notepoints;
    
    [Display(Name = "نقاط الملاحظات")]
    public ICollection<NotepointEntity> Notepoints
    {
        get => _notepoints ??= new List<NotepointEntity>();
        set => _notepoints = value;
    }

    ICollection<NotepointEntity> IHaveMany<NotepointEntity>.Children
    {
        get => Notepoints;
        set => Notepoints = value;
    }
    
    public void AddNotepoint(NotepointEntity notepoint)
    {
        if (notepoint == null)
            return;

        Notepoints.Add(notepoint);
    }

    public bool RemoveNotepoint(NotepointEntity notepoint)
    {
        return Notepoints.Remove(notepoint);
    }
    
    public void ClearNotepoints()
    {
        Notepoints.Clear();
    }

    public void UpdateNotepoints(ICollection<NotepointEntity> notepoints)
    {
        Notepoints = notepoints;
        //ClearNotepoints();
    
        //foreach (var notepoint in notepoints)
        //    AddNotepoint(notepoint);
    }

    public override void Merge(BaseEntity source)
    {
        if (source is NoteEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(NoteEntity source)
    {
        Notepoints?.Clear();
        if (source != null)
        {
            UpdateId(source.Id);
            Title = source.Title;
            //BlobNote = source.BlobNote;
            Note = source.Note;
            LastModified = source.LastModified;

            if (source.Notepoints != null)
            {
                foreach (var notepoint in source.Notepoints)
                    Notepoints.Add(notepoint);
            }
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is NoteEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(NoteEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            Title = Extensions.NonNullUpdate(Title, source.Title);
            //BlobNote = Extensions.NonNullUpdate(BlobNote,source.BlobNote);
            Note = Extensions.NonNullUpdate(Note, source.Note);
            Notepoints.Clear();
            if (source.Notepoints.SafeCount() > 0)
            {
                foreach (var notepoint in source.Notepoints)
                    Notepoints.Add(notepoint);
            }
        }
    }

    public static NoteEntity Create(string title, string note, byte[] blobNote, ICollection<NotepointEntity> notepoints)
    {
        return new NoteEntity(title, note, blobNote, notepoints);
    }

    public override bool Equals(object obj)
    {
        return obj is NoteEntity _toCompare
               && Id == _toCompare.Id
               && Title == _toCompare.Title
               && BlobNote.HaveSimilarItems(_toCompare.BlobNote) 
               && Notepoints.HaveSimilarItems(_toCompare.Notepoints);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
