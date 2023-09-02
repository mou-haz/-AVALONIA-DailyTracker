namespace DailyTracker.Application.Models;

public class ApplogModel : BaseEntityViewWrapper<ApplogEntity>
{
    public ApplogModel(ApplogEntity _Origin)
    {
        UpdateSource(_Origin);
    }

    public ApplogModel() : this(new()) { }

    public bool IsRead
    {
        get => BaseEntity.IsRead;
        set => SetProperty(BaseEntity.IsRead, value, BaseEntity, (o, v) => o.IsRead = v, true);
    }

    public DateTime Datetime
    {
        get => BaseEntity.Datetime;
        set => SetProperty(BaseEntity.Datetime, value, BaseEntity, (o, v) => o.Datetime = v, true);
    }

    public LogType Type
    {
        get => BaseEntity.Type;
        set => SetProperty(BaseEntity.Type, value, BaseEntity, (o, v) => o.Type = v, true);
    }

    public string Source
    {
        get => BaseEntity.Source;
        set => SetProperty(BaseEntity.Source, value, BaseEntity, (o, v) => o.Source = v, true);
    }

    public string Operation
    {
        get => BaseEntity.Operation;
        set => SetProperty(BaseEntity.Operation, value, BaseEntity, (o, v) => o.Operation = v, true);
    }

    public string Message
    {
        get => BaseEntity.Message;
        set => SetProperty(BaseEntity.Message, value, BaseEntity, (o, v) => o.Message = v, true);
    }

    public string Description
    {
        get => BaseEntity.Description;
        set => SetProperty(BaseEntity.Description, value, BaseEntity, (o, v) => o.Description = v, true);
    }
    
    public override bool IsEqual(BaseModel item)
    {
        if (item is ApplogModel)
        {
            var model = item as ApplogModel;
            return Id == model.Id
            && IsRead == model.IsRead
            && Datetime == model.Datetime
            && Type == model.Type
            && Source == model.Source
            && Operation == model.Operation
            && Message == model.Message
            && Description == model.Description;
        }
        else return false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is ApplogModel model)
        {
            Merge(model);
        }
    }

    public void Merge(ApplogModel source)
    {
        if (source == null)
            return;

        Id = source.Id;
        IsRead = source.IsRead;
        Datetime = source.Datetime;
        Source = source.Source;
        Message = source.Message;
        Operation = source.Operation;
        Type = source.Type;
        Description = source.Description;
    }

    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is ApplogModel model)
        {
            NonEmptyUpdate(model);
        }
    }

    private void NonEmptyUpdate(ApplogModel source)
    {
        if (source != null)
        {
            Id = Extensions.NonNullUpdate(Id,source.Id);
            IsRead = Extensions.NonNullUpdate(IsRead,source.IsRead);
            Datetime = Extensions.NonNullUpdate(Datetime,source.Datetime);
            Source = Extensions.NonNullUpdate(Source, source.Source);
            Message = Extensions.NonNullUpdate(Message,source.Message);
            Operation = Extensions.NonNullUpdate(Operation, source.Operation);
            Type = Extensions.NonNullUpdate(Type, source.Type);
            Description = Extensions.NonNullUpdate(Description, source.Description);
        }
    }
}
