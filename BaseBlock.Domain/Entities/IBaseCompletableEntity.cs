namespace DailyTracker.Base.Domain.Entities;

public interface IBaseCompletableEntity: IBaseAuditableEntity
{
    CompletionState CompletionState
    {
        get;
    }
    bool Done
    {
        get;
    }
    DateTime? DoneDate
    {
        get;
        set;
    }
    DateTime DueDate
    {
        get;
        set;
    }
    bool NotRequired
    {
        get;
    }
    bool Required
    {
        get;
    }
}