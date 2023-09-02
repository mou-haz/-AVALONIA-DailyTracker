namespace DailyTracker.Application.Models;

public partial class FinanceModel : BaseEntityViewWrapper<FinanceEntity>
{
    public FinanceModel(FinanceEntity _origin)
    {
        UpdateSource(_origin);
    }

    public FinanceModel() : this(new()) { }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("المحفظة")]
    [Required()]
    public long? WalletId
    {
        get => BaseEntity.WalletId;
        set
        {
            if (value is null)
            {
                return;
            }

            if (SetProperty(BaseEntity.WalletId, value.Value, BaseEntity, (o, v) => o.WalletId = v, true, nameof(WalletId)))
            {
                OnPropertyChanged(nameof(Paid));
                OnPropertyChanged(nameof(WalletName));
            }
        }
    }

    public long? TransferWalletId
    {
        get => BaseEntity.TransferWalletId;
        set => SetProperty(BaseEntity.TransferWalletId, value, BaseEntity, (o, v) => o.TransferWalletId = v, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الجهة المستحقة")]
    public string Relatedentity
    {
        get => BaseEntity.RelatedDisplayName;
        
            //if (Type == FinanceType.Transfer)
            //    return BaseEntity.TransferWallet.Name;
            
            //return BaseEntity.Relatedentity;
        
        set => SetProperty(BaseEntity.Relatedentity, value, BaseEntity, (o, v) => o.Relatedentity = v, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("نوع العملية المالية")]
    public FinanceType Type
    {
        get => BaseEntity.Type;
        set
        {
            if (SetProperty(BaseEntity.Type, value, BaseEntity, (o, v) => o.Type = v, true,nameof(Type)))
            {
                OnPropertyChanged(nameof(NotTransferOperation));
                OnPropertyChanged(nameof(Paid));
            }
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("التصنيف")]
    public string Category
    {
        get => BaseEntity.Category;
        set => SetProperty(BaseEntity.Category, value, BaseEntity, (o, v) => o.Category = v, true);
    }

    public string WalletName => BaseEntity.WalletName;

    [Aggregator(AggregateTypes.Sum)]
    [DisplayName("المبلغ المستحق")]
    public double Due
    {
        get => BaseEntity.Due;
        set => SetProperty(BaseEntity.Due, value, BaseEntity, (o, v) => o.Due = v, true);
    }

    [Aggregator(AggregateTypes.Sum)]
    [DisplayName("المبلغ المدفوع")]
    public double Paid
    {
        get => BaseEntity.Paid;
        set => SetProperty(BaseEntity.Paid, value, BaseEntity, (o, v) => o.Paid = v, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تاريخ الاستحقاق")]
    public DateTime DueDate
    {
        get => BaseEntity.DueDate;
        set => SetProperty(BaseEntity.DueDate, value, BaseEntity, (o, v) => o.DueDate = v, true);
    }

    public string DueDateAsString => BaseEntity.DueDateAsString;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تاريخ الدفع الفعلي")]
    public DateTime? DoneDate
    {
        get => BaseEntity.DoneDate;
        set
        {
            if (SetProperty(BaseEntity.DoneDate, value, BaseEntity, (o, v) => o.DoneDate = v, true,nameof(DoneDate)))
            {
                OnPropertyChanged(nameof(Required));
                OnPropertyChanged(nameof(NotRequired));
                OnPropertyChanged(nameof(Done));
            }
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الملاحظات")]
    public string Notes
    {
        get => BaseEntity.Notes;
        set => SetProperty(BaseEntity.Notes, value, BaseEntity, (o, v) => o.Notes = v, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("تم الانتهاء منه")]
    public bool Done => BaseEntity.Done;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("مطلوب")]
    public bool Required => BaseEntity.Required;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("غير مطلوب")]
    public bool NotRequired => BaseEntity.NotRequired;

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الحالة")]
    public CompletionState CompletionState => BaseEntity.CompletionState;

    public bool NotTransferOperation => BaseEntity.NotTransferOperation;

    public override bool IsEqual(BaseModel item)
    {
        if (item is FinanceModel)
        {
            var model = item as FinanceModel;
            return Id == model.Id
            && WalletId == model.WalletId
            && TransferWalletId == model.TransferWalletId
            && Relatedentity == model.Relatedentity
            && Type == model.Type
            && Category == model.Category
            && Due == model.Due
            && Paid == model.Paid
            && DueDate == model.DueDate
            && DoneDate == model.DoneDate
            && ((Notes?.Replace("\r", "").Replace("\n", "") ?? "") == (model.Notes?.Replace("\r", "").Replace("\n", "") ?? ""));
        }
        else return false;
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is FinanceModel model)
        {
            Merge(model);
        }
    }

    public void Merge(FinanceModel source)
    {
        if (source != null)
        {
            //////UpdateMode = UpdateMode.Internal;

            Id = source.Id;
            WalletId = source.WalletId;
            TransferWalletId = source.TransferWalletId;
            Relatedentity = source.Relatedentity;
            Type = source.Type;
            Category = source.Category;
            Due = source.Due;
            Paid = source.Paid;
            DueDate = source.DueDate;
            DoneDate = source.DoneDate;
            LastModified = source.LastModified;
            Notes = source.Notes;

            ////UpdateMode = UpdateMode.Unknown;
        }
    }

    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is FinanceModel model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(FinanceModel source)
    {
        if (source != null)
        {
            ////UpdateMode = UpdateMode.Internal;
            
            Id = Extensions.NonNullUpdate(Id, source.Id);
            Relatedentity = Extensions.NonNullUpdate(Relatedentity, source.Relatedentity);
            WalletId = Extensions.NonNullUpdate(WalletId, source.WalletId, WalletId is null || WalletId == 0);
            TransferWalletId = Extensions.NonNullUpdate(TransferWalletId, source.TransferWalletId);
            Type = Extensions.NonNullUpdate(Type, source.Type);
            Category = Extensions.NonNullUpdate(Category, source.Category);
            Due = Extensions.NonNullUpdate(Due, source.Due);
            Paid = Extensions.NonNullUpdate(Paid, source.Paid);
            DueDate = Extensions.NonNullUpdate(DueDate, source.DueDate);
            DoneDate = Extensions.NonNullUpdate(DoneDate, source.DoneDate);
            LastModified = Extensions.NonNullUpdate(LastModified, source.LastModified);
            Notes = Extensions.NonNullUpdate(Notes, source.Notes);
            
            //UpdateMode = UpdateMode.Unknown;
        }
    }

    public ComparableCollection<DateTime> GetProgressTimelinePoints
    {
        get
        {
            List<ComparableRecord<DateTime>> points = new() 
            {
                new ComparableRecord<DateTime>($"المطلوب : {Due} \n الموعد النهائي - {Id}", DueDate)
            };

            if (DoneDate is not null)
            {
                points.Add(new ComparableRecord<DateTime>($"المدفوع : {Paid} \n موعد الدفع الفعلي - {Id}", DoneDate.Value));
            }

            return new(points, _ => _.Ticks);
        }
    }
}
