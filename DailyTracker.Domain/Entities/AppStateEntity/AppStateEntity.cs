namespace DailyTracker.Domain;

public partial class AppStateEntity : BaseEntity
{
    public AppStateEntity() { }

    public bool FinanceWalletTriggersEnabled { get;set; }

    public override void Merge(BaseEntity source)
    {
        if (source is AppStateEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(AppStateEntity source)
    {
        if (source != null)
        {
            UpdateId(source.Id);
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is AppStateEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(AppStateEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            FinanceWalletTriggersEnabled = Extensions.NonNullUpdate(FinanceWalletTriggersEnabled, source.FinanceWalletTriggersEnabled);
        }
    }
}