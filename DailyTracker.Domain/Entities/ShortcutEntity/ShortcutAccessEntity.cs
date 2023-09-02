using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Domain;

public class ShortcutAccessEntity : BaseEntity, IHaveOne<ShortcutEntity>
{
    public long ShortcutId { get; set; }
    
    public virtual ShortcutEntity Shortcut { get; set; }
    
    [Display(Name = "التاريخ")]
    public DateTime Datetime { get; set; }

    //long? IHaveOne<ShortcutEntity>.ParentId => ShortcutId;

    [Projectable]
    public long? GetParentId() => ShortcutId;

    long? IHaveOne<ShortcutEntity>.SetParentId(long? Id) => ShortcutId = Id.GetValueOrDefault();

    public override void Merge(BaseEntity entity) => throw new NotImplementedException();
    public override void NonEmptyMerge(BaseEntity entity) => throw new NotImplementedException();

    public override bool Equals(object obj)
    {
        return obj is ShortcutAccessEntity _toCompare
               && Id == _toCompare.Id
               && ShortcutId == _toCompare.ShortcutId
               && Datetime.NearlyEquals(_toCompare.Datetime);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
