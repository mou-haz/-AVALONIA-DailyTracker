using System.Linq.Expressions;
using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Domain;

public partial class ShortcutEntity : 
    BaseAuditableEntity,
    IHaveMany<ShortcutEntity>,IHaveMany<ShortcutAccessEntity>,
    IHaveOne<ShortcutEntity>, IHaveOne<ProcessEntity>
{
    public ShortcutEntity() { }

    public ShortcutEntity(string name, string info, long? process_id, long? parent_id, ICollection<ShortcutAccessEntity> accessHistory, ICollection<ShortcutEntity> shortcuts, long? id = null, DateTime? lastModified = null)
        : base(id, lastModified)
    {
        Name = name;
        Info = info;
        ProcessId = process_id;
        ParentId = parent_id;
        AccessHistory = accessHistory;
        Shortcuts = shortcuts;
    }

    public override void UpdateId(long? id = null)
    {
        base.UpdateId(id);

        foreach (var _shortcut in Shortcuts)
        {
            _shortcut.ParentId = Id;
        }

        foreach (var _history in AccessHistory)
        {
            _history.ShortcutId = Id;
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name="الاسم")]
    public string Name { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name="معلومات")]
    public string Info { get; set; }

    public long? ProcessId { get; set; }

    public long? ParentId { get; set; }

    [Projectable]
    public long? GetParentId() => ParentId;
    //long? IHaveOne<ShortcutEntity>.ParentId => ParentId;
    long? IHaveOne<ShortcutEntity>.SetParentId(long? Id) => ParentId = Id.GetValueOrDefault();

    [Projectable(UseMemberBody =nameof(ProcessIdExpression))]
    long? IHaveOne<ProcessEntity>.GetParentId() => ProcessId;

    private static Expression<Func<ShortcutEntity, long?>> ProcessIdExpression => _ => _.ProcessId;

    //long? IHaveOne<ProcessEntity>.ParentId => ProcessId;
    long? IHaveOne<ProcessEntity>.SetParentId(long? Id) => ProcessId = Id.GetValueOrDefault();

    [Aggregator(AggregateTypes.Sum)]
    [Display(Name="عدد الاختصارات الفرعية")]
    [Projectable]
    public int ChildrenCount => Shortcuts != null ? Shortcuts.Count : 0;
    
    [Projectable]
    //public bool HasChildren => ChildrenCount > 0;
    public bool HasChildren => Shortcuts != null && Shortcuts.Any();

    [Aggregator(AggregateTypes.Count)]
    [Display(Name="عدد مرات الاستخدام")]
    [Projectable]
    public int AccessCount => AccessHistory != null ? AccessHistory.Count : 0;

    private ICollection<ShortcutAccessEntity> _accessHistory;
    public virtual ICollection<ShortcutAccessEntity> AccessHistory
    {
        get => _accessHistory ??= new List<ShortcutAccessEntity>();
        set => _accessHistory = value;
    }

    private ICollection<ShortcutEntity> _shortcuts;
    public virtual ICollection<ShortcutEntity> Shortcuts
    {
        get => _shortcuts ??= new List<ShortcutEntity>();
        set => _shortcuts = value;
    }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name="العملية")] 
    public virtual ProcessEntity Process { get; set; }


    [Aggregator(AggregateTypes.Count)]
    [Display(Name="الاختصار السابق في الدرجة")] 
    public virtual ShortcutEntity Parent { get; set; }

    ICollection<ShortcutEntity> IHaveMany<ShortcutEntity>.Children
    {
        get => Shortcuts;
        set => Shortcuts = value;
    }

    ICollection<ShortcutAccessEntity> IHaveMany<ShortcutAccessEntity>.Children
    {
        get => AccessHistory;
        set => AccessHistory = value;
    }

    public override void Merge(BaseEntity source)
    {
        if (source is ShortcutEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(ShortcutEntity source)
    {
        if (source != null)
        {
            UpdateId(source.Id);
            Name = source.Name;
            Info = source.Info;
            ProcessId = source.ProcessId;
            ParentId = source.ParentId;
            LastModified = source.LastModified;
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is ShortcutEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(ShortcutEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            Name = Extensions.NonNullUpdate(Name, source.Name);
            Info = Extensions.NonNullUpdate(Info, source.Info);
            ProcessId = Extensions.NonNullUpdate(ProcessId, source.ProcessId);
            ParentId = Extensions.NonNullUpdate(ParentId, source.ParentId);
            LastModified = Extensions.NonNullUpdate(LastModified, source.LastModified);
        }
    }

    public static ShortcutEntity Create(string name, string info, long? process_id, long? parent_id, ICollection<ShortcutAccessEntity> accessHistory, ICollection<ShortcutEntity> shortcuts)
    {
        return new(name, info, process_id, parent_id, accessHistory, shortcuts);
    }
    public override bool Equals(object obj)
    {
        return obj is ShortcutEntity _toCompare
               && Id == _toCompare.Id
               && ParentId == _toCompare.ParentId
               && Name == _toCompare.Name
               && Info == _toCompare.Info
               && ProcessId == _toCompare.ProcessId
               && AccessHistory.HaveSimilarItems(_toCompare.AccessHistory);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
