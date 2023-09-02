using System.ComponentModel.DataAnnotations;

namespace DailyTracker.Base.Domain.Entities;

public abstract class BaseAuditableEntity : BaseEntity, IBaseAuditableEntity
{
    public BaseAuditableEntity(long? id = null, DateTime? lastModified = null)
        : base(id)
    {
        LastModified = lastModified ?? DateTime.Now;
    }

    [Display(Name = "تاريخ آخر تعديل")]
    public DateTime LastModified
    {
        get; set;
    }
}
