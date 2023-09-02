namespace DailyTracker.Base.Application;

public interface IComparableViewRecordsSource
{
    public IEnumerable<ComparableViewRecord> ComparableViewRecords { get; }
}
