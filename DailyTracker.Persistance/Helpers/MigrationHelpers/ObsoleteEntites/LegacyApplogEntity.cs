namespace DailyTracker.Persistance.Helpers;

internal sealed class LegacyApplogEntity
{
    public LegacyApplogEntity()
    {

    }

    public LegacyApplogEntity(ApplogEntity entity)
    {
        Id = entity.Id;
        Datetime = entity.Datetime;
        Type = entity.Type;
        Source = entity.Source;
        Operation = entity.Operation;
        Message = entity.Message;
        Description = entity.Description;
        IsRead = entity.IsRead;
        LastModified = entity.LastModified;
    }

    public long Id { get; set; }

    public DateTime LastModified { get; set; }

    public bool IsRead { get; set; }

    public DateTime Datetime { get; set; }

    public LogType Type { get; set; }

    public string Source { get; set; }

    public string Operation { get; set; }

    public string Message { get; set; }

    public string Description { get; set; }

    public ApplogEntity AsApplogEntity
    {
        get
        {
            var _temp = new ApplogEntity()
            {
                Datetime = Datetime,
                Type = Type,
                Source = Source,
                Operation = Operation,
                Message = Message,
                Description = Description,
                IsRead = IsRead,
                LastModified = LastModified,
            };

            _temp.UpdateId(Id);
            return _temp;
        }
    }
}