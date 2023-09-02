namespace DailyTracker.Application.Models;

public partial class NotesModel : BaseEntityViewWrapper<NoteEntity>
{
    public NotesModel(NoteEntity _origin)
    {
        UpdateSource(_origin);
    }

    public NotesModel()
        : this(new())
    {
    }

    public string Title
    {
        get => BaseEntity.Title;
        set => SetProperty(BaseEntity.Title, value, BaseEntity, (o, v) => o.Title = v, true);
    }

    public string Note
    {
        get => BaseEntity.Note;
        set => SetProperty(BaseEntity.Note, value, BaseEntity, (o, v) => o.Note = v, true);
    }

    //public byte[] BlobNote
    //{
    //    get => BaseEntity.BlobNote;
    //    set => SetProperty(BaseEntity.BlobNote, value, BaseEntity, (o, v) => o.BlobNote = v, true);
    //}

    [ObservableProperty]
    private ObservableCollection<NotePointModel> _notepoints;
    //public ObservableCollection<NotePointModel> Notepoints
    //{
    //    get => _notepoints;
    //    set
    //    {
    //        if (_notepoints == null)
    //        {
    //            _notepoints = value;
    //        }
    //        else if (value == null)
    //        {
    //            _notepoints.Clear();
    //        }
    //        else
    //        {
    //            _notepoints.Clear();
    //            foreach (var item in value)
    //            {
    //                _notepoints.Add(item);
    //            }
    //        }
    //    }
    //}

    public async override void UpdateBaseEntity(NoteEntity baseEntity)
    {
        base.UpdateBaseEntity(baseEntity);

        Note = await HelperMethods.Decrypt(baseEntity.BlobNote);
        Notepoints = new(BaseEntity.Notepoints?.Select(notepoint => new NotePointModel(notepoint)));
    }

    public override NoteEntity GetBaseEntity()
    {
        var _baseEntity = base.GetBaseEntity();

        _baseEntity.UpdateNotepoints(Notepoints?.Select(_ => _.GetBaseEntity()).ToList());
        _baseEntity.BlobNote = HelperMethods.TopEncrypt(Note).Result;

        return _baseEntity;
    }

    public override bool IsEqual(BaseModel item)
    {
        if (item is NotesModel)
        {
            var model = item as NotesModel;
            return Id == model.Id
            //&& BlobNote == model.BlobNote
            && Note == model.Note
            && Title == model.Title;
        }
        else return false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is NotesModel model)
        {
            Merge(model);
        }
    }

    public void Merge(NotesModel source)
    {
        Notepoints?.Clear();
        if (source != null)
        {
            Id = source.Id;
            Title = source.Title;
            Note = source.Note;
            LastModified = source.LastModified;

            if ((source.Notepoints is not null && source.Notepoints.Any()) || Notepoints.Any())
            {
                Notepoints = new(source.Notepoints.Select(_ => { _.NoteId = Id; return _; }));
            }

            //if (source.Notepoints != null)
            //{
            //    foreach (var notepoint in source.Notepoints)
            //        Notepoints.Add(notepoint);
            //}
        }
    }

    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is NotesModel model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(NotesModel source)
    {
        if (source != null)
        {
            Id = Extensions.NonNullUpdate(Id, source.Id);
            Title = Extensions.NonNullUpdate(Title, source.Title);
            Note = Extensions.NonNullUpdate(Note, source.Note);

            if (Notepoints.SafeCount() == 0)
            {
                var _source = source.Notepoints?.Count > 0
                    ? source.Notepoints?.Select(_ => { _.NoteId = Id; return _; })
                    : null;

                Notepoints = _source is null ? new() : new(_source);
            }
        }
    }
}
