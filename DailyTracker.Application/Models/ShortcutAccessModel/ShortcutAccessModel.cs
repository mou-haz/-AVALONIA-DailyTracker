namespace DailyTracker.Application.Models;

public class ShortcutAccessModel : BaseEntityViewWrapper<ShortcutAccessEntity>
{
    public ShortcutAccessModel(ShortcutAccessEntity _Origin)
    {
        UpdateSource(_Origin);
    }

    public ShortcutAccessModel() : this(new()) { }

    public long Shortcut_id 
    {
        get => BaseEntity.ShortcutId;
        set => SetProperty(BaseEntity.ShortcutId, value, BaseEntity, (o, v) => o.ShortcutId = v, true);
    }

    public DateTime Datetime
    {
        get => BaseEntity.Datetime;
        set => SetProperty(BaseEntity.Datetime, value, BaseEntity, (o, v) => o.Datetime = v, true);
    }

    public override void Merge(ObservableValidator model) => throw new NotImplementedException();
    public override void NonEmptyMerge(ObservableValidator source) => throw new NotImplementedException();
    public override bool IsEqual(BaseModel model) => throw new NotImplementedException();
}
