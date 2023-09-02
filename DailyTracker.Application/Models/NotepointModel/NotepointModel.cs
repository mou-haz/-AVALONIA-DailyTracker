namespace DailyTracker.Application.Models;

public partial class NotePointModel : BaseEntityViewWrapper<NotepointEntity>
{
    public NotePointModel(NotepointEntity _origin)
    {
        UpdateSource(_origin);
    }

    public NotePointModel() : this(new()) { }

    public long NoteId
    {
        get => BaseEntity.NoteId;
        set => SetProperty(BaseEntity.NoteId, value, BaseEntity, (o, v) => o.NoteId = v, true);
    }

    public string Description
    {
        get => BaseEntity.Description;
        set => SetProperty(BaseEntity.Description, value, BaseEntity, (o, v) => o.Description = v, true);
    }

    [Aggregator(AggregateTypes.Sum)]
    public double Value
    {
        get => BaseEntity.Value;
        set => SetProperty(BaseEntity.Value, value, BaseEntity, (o, v) => o.Value = v, true);
    }

    public DateTime Datetime
    {
        get => BaseEntity.Datetime;
        set => SetProperty(BaseEntity.Datetime, value, BaseEntity, (o, v) => o.Datetime = v, true);
    }

    public override bool IsEqual(BaseModel item)
    {
        if (item is NotePointModel)
        {
            var model = item as NotePointModel;
            return Id == model.Id
            && NoteId == model.NoteId
            && Description == model.Description
            && Value == model.Value
            && Datetime == model.Datetime;
        }
        else return false;
    }
    public override void Merge(ObservableValidator source)
    {
        if (source is NotePointModel model)
        {
            Merge(model);
        }
    }

    public void Merge(NotePointModel source)
    {
        if (source != null)
        {
            Id = source.Id;
            NoteId = source.NoteId;
            Description = source.Description;
            Datetime = source.Datetime;
            Value = source.Value;
        }
    }
    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is NotePointModel model)
        {
            NonEmptyUpdate(model);
        }
    }
    public void NonEmptyUpdate(NotePointModel source)
    {
        if (source != null)
        {
            Id = Extensions.NonNullUpdate(Id, source.Id);
            NoteId = Extensions.NonNullUpdate(NoteId, source.NoteId);
            Description = Extensions.NonNullUpdate(Description, source.Description);
            Datetime = Extensions.NonNullUpdate(Datetime, source.Datetime);
            Value = Extensions.NonNullUpdate(Value, source.Value);
        }
    }
}