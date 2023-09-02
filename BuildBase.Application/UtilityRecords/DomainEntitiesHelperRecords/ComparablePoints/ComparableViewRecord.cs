namespace DailyTracker.Base.Application;

public sealed record ComparableViewRecord(string Description,
    object Value,
    double ComparableValue,
    IEnumerable<ObjectDescriptionPairRecord> ObjectDescriptionPairRecords = null);
