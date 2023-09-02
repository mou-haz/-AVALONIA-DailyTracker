namespace DailyTracker.Domain;

public class ApplogEntity : BaseAuditableEntity
{
    public ApplogEntity() { }

    private ApplogEntity(bool isRead, DateTime datetime, LogType type, string source, string operation, string message, string add_info, long? id = null, DateTime? lastModified = null)
        : base(id, lastModified)
    {
        IsRead = isRead;
        Datetime = datetime;
        Type = type;
        Source = source;
        Operation = operation;
        Message = message;
        Description = add_info;
    }

    public bool IsRead { get; set; }

    public DateTime Datetime { get; set; }

    public LogType Type { get; set; }

    public string Source { get; set; }

    public string Operation { get; set; }

    public string Message { get; set; }

    public string Description { get; set; }

    public override void Merge(BaseEntity source)
    {
        if (source is ApplogEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(ApplogEntity source)
    {
        if (source == null)
            return;

        UpdateId(source.Id);
        IsRead = source.IsRead;
        Datetime = source.Datetime;
        Source = source.Source;
        Message = source.Message;
        Operation = source.Operation;
        Type = source.Type;
        Description = source.Description;
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is ApplogEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    private void NonEmptyUpdate(ApplogEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id,source.Id));
            IsRead = Extensions.NonNullUpdate(IsRead,source.IsRead);
            Datetime = Extensions.NonNullUpdate(Datetime,source.Datetime);
            Source = Extensions.NonNullUpdate(Source, source.Source);
            Message = Extensions.NonNullUpdate(Message,source.Message);
            Operation = Extensions.NonNullUpdate(Operation, source.Operation);
            Type = Extensions.NonNullUpdate(Type, source.Type);
            Description = Extensions.NonNullUpdate(Description, source.Description);
        }
    }

    public static ApplogEntity Create(bool isRead, DateTime datetime, LogType type, string source, string operation, string message, string description)
    {
        return new(isRead, datetime, type, source, operation, message,description);
    }

    public override bool Equals(object obj)
    {
        return obj is ApplogEntity _toCompare
               && Id == _toCompare.Id
               && Datetime.NearlyEquals(_toCompare.Datetime)
               && Description == _toCompare.Description
               && Message == _toCompare.Message
               && Operation == _toCompare.Operation
               && Source == _toCompare.Source
               && Type == _toCompare.Type
               && IsRead == _toCompare.IsRead;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
