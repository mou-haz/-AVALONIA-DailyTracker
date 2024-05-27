using DailyTracker.Base.Application.UtilityRecords.DomainEntitiesHelperRecords.ComparablePoints;

namespace DailyTracker.Controls;

public sealed record PointRecord(double X, double Y, object Value, string Description, IEnumerable<ObjectDescriptionPairRecord> ObjectDescriptionPairRecords = null)
{
    public Point Point => new(X, Y);

    public Thickness Thickness => new(X, 0, 0, 0);
}
