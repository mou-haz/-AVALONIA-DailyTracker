using System.Diagnostics;
using DailyTracker.Base.Domain.Helpers;
using Microsoft.VisualBasic;

namespace DailyTracker.Domain;

public class WalletEntity : BaseAuditableEntity,IHaveMany<FinanceEntity>
{
    public WalletEntity() { }
    private WalletEntity(long? Id,string name, double credit,DateTime? modifiedDate)
        :base(Id, modifiedDate)
    {
        Name = name;
        Credit = credit;
    }

    [Display(Name ="الاسم")]
    public string Name { get; set; }

    [Display(Name = "الرصيد")]
    public double Credit { get; set; }

    public ICollection<FinanceEntity> Finances { get; set; }
    public ICollection<FinanceEntity> TransferFinances { get; set; }
    
    ICollection<FinanceEntity> IHaveMany<FinanceEntity>.Children
    {
        get => Finances;
        set => Finances = value;
    }

    public override void Merge(BaseEntity source)
    {
        if (source is WalletEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(WalletEntity source)
    {
        if (source == null)
            return;

        UpdateId(source.Id);
        Name = source.Name;
        Credit = source.Credit;
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is WalletEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(WalletEntity source)
    {
        if (source == null)
            return;

        UpdateId(Extensions.NonNullUpdate(Id, source.Id));
        Name = Extensions.NonNullUpdate(Name, source.Name);
        Credit = Extensions.NonNullUpdate(Credit, source.Credit);
    }

    public static WalletEntity Create(string name,double credit)
    {
        CheckRule(new CheckWalletNameValidity(name));

        return new WalletEntity(null,name,credit, null);
    }

    public override bool Equals(object obj)
    {
        return obj is WalletEntity _toCompare
            && Id == _toCompare.Id
            && Name == _toCompare.Name
            && Credit == _toCompare.Credit;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}