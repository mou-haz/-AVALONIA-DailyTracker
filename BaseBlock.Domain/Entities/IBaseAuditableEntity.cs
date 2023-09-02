namespace DailyTracker.Base.Domain.Entities;

public interface IBaseAuditableEntity : IBaseEntity
{
    DateTime LastModified
    {
        get;
        set;
    }
}