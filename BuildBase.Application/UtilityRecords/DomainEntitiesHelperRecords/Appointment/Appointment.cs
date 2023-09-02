namespace DailyTracker.Base.Application;

public sealed record Appointment(
    long Id ,
    bool AllDay,
    DateTime Start,
    DateTime End,
    int LabelId,
    string Subject,
    string Description,
    string Location,
    string RecurrenceInfo)
{
    public Appointment()
        : this(0, false, DateTime.Now, DateTime.Now, 0, "", "", "", "")
    {
    }
}
