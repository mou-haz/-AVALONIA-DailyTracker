namespace DailyTracker.Application.Models;

public partial class CheckpointModel : BaseEntityViewWrapper<CheckpointEntity>
{
    public CheckpointModel(CheckpointEntity _checkpoint)
    {
        UpdateSource(_checkpoint);
    }

    public CheckpointModel() : this(new()) { }

    public long TodoId
    {
        get => BaseEntity.TodoId;
        set => SetProperty(BaseEntity.TodoId, value, BaseEntity, (c, v) => { c.TodoId = v; OnPropertyChanged(nameof(TodoId)); }, true);
    }

    public string Name
    {
        get => BaseEntity.Name;
        set => SetProperty(BaseEntity.Name, value, BaseEntity, (c, v) => { c.Name = v; OnPropertyChanged(nameof(Name)); }, true);
    }

    public DateTime CheckpointStartdate
    {
        get => BaseEntity.CheckpointStartdate;
        set => SetProperty(BaseEntity.CheckpointStartdate, value, BaseEntity, (c, v) => { c.CheckpointStartdate = v; OnPropertyChanged(nameof(CheckpointStartdate)); }, true);
    }

    public DateTime? CheckpointDonedate
    {
        get => BaseEntity.CheckpointDonedate;
        set => SetProperty(BaseEntity.CheckpointDonedate, value, BaseEntity, (c, v) => { c.CheckpointDonedate = v; OnPropertyChanged(nameof(CheckpointDonedate)); }, true);
    }

    public override bool IsEqual(BaseModel item)
    {
        if (item is CheckpointModel)
        {
            var model = item as CheckpointModel;
            return Id == model.Id
            && TodoId == model.TodoId
            && Name == model.Name
            && CheckpointStartdate == model.CheckpointStartdate
            && CheckpointDonedate == model.CheckpointDonedate;
        }
        else return false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is CheckpointModel model)
        {
            Merge(model);
        }
    }

    public void Merge(CheckpointModel source)
    {
        if (source != null)
        {
            Id = source.Id;
            TodoId = source.TodoId;
            Name = source.Name;
            CheckpointStartdate = source.CheckpointStartdate;
            CheckpointDonedate = source.CheckpointDonedate;
        }
    }

    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is CheckpointModel model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(CheckpointModel source)
    {
        if (source != null)
        {
            Id = Extensions.NonNullUpdate(Id, source.Id);
            TodoId = Extensions.NonNullUpdate(TodoId, source.TodoId);
            Name = Extensions.NonNullUpdate(Name, source.Name);
            CheckpointStartdate = Extensions.NonNullUpdate(CheckpointStartdate, source.CheckpointStartdate);
            CheckpointDonedate = Extensions.NonNullUpdate(CheckpointDonedate, source.CheckpointDonedate);
        }
    }
}
