namespace DailyTracker.Domain;

public partial class SettingsEntity :BaseAuditableEntity
{
    public byte[] HashedMainpassword { get; set; }

    public string SerialNumber { get; set; }

    public string WebPage { get; set; }

    public string Phone { get; set; }

    public string Address { get; set; }

    public string Email { get; set; }

    public string UserName { get; set; }

    public override void Merge(BaseEntity entity) => throw new NotImplementedException();
    public override void NonEmptyMerge(BaseEntity entity) => throw new NotImplementedException();
}
