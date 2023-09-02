using DailyTracker.Base.Domain.Helpers;
namespace DailyTracker.Domain;

public class FinanceEntity : BaseCompletableEntity, IHaveOne<WalletEntity>
{
    public FinanceEntity() : base(DateTime.Now, null) { }

    private FinanceEntity(string relatedEntity, FinanceType type, long walletId, WalletEntity transferWallet, string category, double due, double paid, DateTime dueDate, DateTime? doneDate, string notes, long? Id, DateTime? modifiedDate)
     : base(dueDate, doneDate, Id, modifiedDate)
    {
        Relatedentity = relatedEntity;
        Type = type;
        WalletId = walletId;
        TransferWallet = transferWallet;
        TransferWalletId = transferWallet.Id;
        Category = category;
        Due = due;
        Paid = paid;
        Notes = notes;
    }

    public string Relatedentity { get; set; }
    
    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "نوع العملية المالية")] 
    public FinanceType Type { get; set; }

    public long WalletId { get; set; }

    public long? TransferWalletId { get; set; } = null;
    
    [Display(Name = "المحفظة المحول إليها")]
    public virtual WalletEntity TransferWallet { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name="التصنيف")] 
    public string Category { get; set; }
    
    public string WalletName => Wallet?.Name;

    [Aggregator(AggregateTypes.Sum)]
    [Display(Name = "المبلغ المستحق")] 
    public double Due { get; set; }

    [Aggregator(AggregateTypes.Sum)]
    [Display(Name = "المبلغ المدفوع")] 
    public double Paid { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "الملاحظات")] 
    public string Notes { get; set; }

    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    [Aggregator(AggregateTypes.Count)]
    [Display(Name ="الجهة المستحقة")] 
    public string RelatedDisplayName => IsTransferOperation ? (TransferWallet?.Name ?? "") : Relatedentity;

    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public double AdjustedPaid => (Type?.Equals(FinanceType.Income) ?? false)
        ? Paid
        : Paid * -1;

    [Projectable]
    public bool IsTransferOperation => Type == FinanceType.Transfer;
    
    [Projectable]
    public bool NotTransferOperation => !(Type == FinanceType.Transfer);

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "المحفظة")] 
    public virtual WalletEntity Wallet { get; set; }

    [Projectable]
    public long? GetParentId() => WalletId;

    long? IHaveOne<WalletEntity>.SetParentId(long? Id) => WalletId = Id.GetValueOrDefault();

    //long? IHaveOne<WalletEntity>.ParentId => WalletId;

    public override void Merge(BaseEntity source)
    {
        if (source is FinanceEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(FinanceEntity source)
    {
        if (source != null)
        {
            UpdateId(source.Id);
            WalletId = source.WalletId;
            Relatedentity = source.Relatedentity;
            Type = source.Type;
            Category = source.Category;
            Due = source.Due;
            Paid = source.Paid;
            DueDate = source.DueDate;
            DoneDate = source.DoneDate;
            LastModified = source.LastModified;
            Notes = source.Notes;
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is FinanceEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(FinanceEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            Relatedentity = Extensions.NonNullUpdate(Relatedentity, source.Relatedentity);
            WalletId = Extensions.NonNullUpdate(WalletId, source.WalletId);
            Type = Extensions.NonNullUpdate(Type, source.Type);
            Category = Extensions.NonNullUpdate(Category, source.Category);
            Due = Extensions.NonNullUpdate(Due, source.Due);
            Paid = Extensions.NonNullUpdate(Paid, source.Paid);
            DueDate = Extensions.NonNullUpdate(DueDate, source.DueDate);
            DoneDate = Extensions.NonNullUpdate(DoneDate, source.DoneDate);
            LastModified = Extensions.NonNullUpdate(LastModified, source.LastModified);
            Notes = Extensions.NonNullUpdate(Notes, source.Notes);
        }
    }

    public static FinanceEntity Create(string relatedEntity,FinanceType type,long walletId,WalletEntity transferWallet,string category, double due,double paid,DateTime DueDate,DateTime? DoneDate,string notes)
    {
        CheckRule(new CheckFinanceTypeNotNull(type));
        CheckRule(new CheckFinanceTransferWalletValidity(transferWallet,type));
        CheckRule(new CheckFinanceRelatedentityValidity(relatedEntity,type));

        return new FinanceEntity(relatedEntity, type, walletId, transferWallet, category, due, paid, DueDate, DoneDate, notes, null,null);
    }
    public override bool Equals(object obj)
    {
        return obj is FinanceEntity _toCompare
               && Id == _toCompare.Id
               && Relatedentity == _toCompare.Relatedentity
               && WalletId == _toCompare.WalletId
               && Due == _toCompare.Due
               && Category == _toCompare.Category
               && Paid == _toCompare.Paid
               && DueDate.NearlyEquals(_toCompare.DueDate)
               && DoneDate.NearlyEquals(_toCompare.DoneDate)
               && Notes == _toCompare.Notes;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
