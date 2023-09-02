namespace DailyTracker.Application.Models;

public partial class WalletModel : BaseEntityViewWrapper<WalletEntity>
{
    public WalletModel(WalletEntity _origin)
    {
        UpdateSource(_origin);
    }

    public WalletModel() : this(new()) { }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("اسم المحفظة")]
    public string Name
    {
        get => BaseEntity.Name;
        set => SetProperty(BaseEntity.Name, value, BaseEntity, (o, v) => o.Name = v, true);
    }

    [Aggregator(AggregateTypes.Sum)]
    [DisplayName("الرصيد")]
    public double Credit
    {
        get => BaseEntity.Credit;
        set => SetProperty(BaseEntity.Credit, value, BaseEntity, (o, v) => o.Credit = v, true);
    }

    public override bool IsEqual(BaseModel item)
    {
        if (item is WalletModel)
        {
            var model = item as WalletModel;
            return Id == model.Id
                && Credit == model.Credit
                && Name == model.Name;
        }
        else return false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is WalletModel model)
        {
            Merge(model);
        }
    }

    public void Merge(WalletModel source)
    {
        if (source != null)
        {
            Id = source.Id;
            Name = source.Name;
            Credit = source.Credit;
        }
    }
    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is WalletModel model)
        {
            NonEmptyUpdate(model);
        }
    }
    public void NonEmptyUpdate(WalletModel source)
    {
        if (source != null)
        {
            Id = Extensions.NonNullUpdate(Id, source.Id);
            Name = Extensions.NonNullUpdate(Name, source.Name);
            Credit = Extensions.NonNullUpdate(Credit, source.Credit);
        }
    }
}