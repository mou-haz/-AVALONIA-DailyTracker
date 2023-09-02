using System.Linq;

namespace DailyTracker.Application.Models;

public partial class ShortcutModel : BaseEntityViewWrapper<ShortcutEntity>
{
    public ShortcutModel(ShortcutEntity _Origin)
    {
        UpdateSource(_Origin);
    }

    public ShortcutModel() : this(new()) { }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("الاسم")]
    public string Name
    {
        get => BaseEntity.Name;
        set => SetProperty(BaseEntity.Name, value, BaseEntity, (o, v) => o.Name = v, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("معلومات")]
    public string Info
    {
        get => BaseEntity.Info;
        set => SetProperty(BaseEntity.Info, value, BaseEntity, (o, v) => o.Info = v, true);
    }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("العملية")]
    public long? ProcessId
    {
        get => BaseEntity.ProcessId;
        set => SetProperty(BaseEntity.ProcessId, value, BaseEntity, (o, v) => o.ProcessId = v, true);
    }

    public long? ParentId
    {
        get => BaseEntity.ParentId;
        set => SetProperty(BaseEntity.ParentId, value, BaseEntity, (o, v) => o.ParentId = v, true);
    }
    
    [Aggregator(AggregateTypes.Sum)]
    [DisplayName("عدد الاختصارات الفرعية")]
    public int ChildrenCount => BaseEntity.ChildrenCount;

    public bool HasChildren => BaseEntity.HasChildren;

    public bool HasHiddenChildren { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [DisplayName("عدد مرات الاستخدام")]
    public int AccessCount => BaseEntity.AccessCount;

    private ObservableCollection<ShortcutAccessModel> _accessHistory = new();
    public ObservableCollection<ShortcutAccessModel> AccessHistory
    {
        get => _accessHistory;
        set
        {
            if (_accessHistory == null)
            {
                _accessHistory = value;
            }
            else if (value == null)
            {
                _accessHistory.Clear();
            }
            else
            {
                _accessHistory.Clear();
                foreach (var item in value)
                {
                    _accessHistory.Add(item);
                }
            }
        }
    }

    private ObservableCollection<ShortcutModel> _shortcuts;
    public ObservableCollection<ShortcutModel> Shortcuts
    {
        get => _shortcuts;
        set
        {
            if (_shortcuts == null)
            {
                _shortcuts = value;
            }
            else if (value == null)
            {
                _shortcuts.Clear();
            }
            else
            {
                _shortcuts.Clear();
                foreach (var item in value)
                {
                    _shortcuts.Add(item);
                }
            }
        }
    }

    public override void UpdateBaseEntity(ShortcutEntity entity)
    {
        base.UpdateBaseEntity(entity);

        if (BaseEntity.Shortcuts != null)
        {
            Shortcuts = new ObservableCollection<ShortcutModel>(BaseEntity.Shortcuts.Select(shortcut => new ShortcutModel(shortcut)));
        }

        _shortcuts.CollectionChanged += (c, args) =>
        {
            switch (args.Action)
            {
                case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                    foreach (var item in args.NewItems)
                    {
                        if (item is ShortcutModel shortcut)
                        {
                            BaseEntity.Shortcuts.Add(shortcut.GetBaseEntity());
                        }
                    }
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                    foreach (var item in args.OldItems)
                    {
                        if (item is ShortcutModel shortcut)
                        {
                            var result = BaseEntity.Shortcuts.Remove(shortcut.GetBaseEntity());
                        }
                    }
                    break;
                default:
                    BaseEntity.Shortcuts = Shortcuts
                    .Select(check => check.GetBaseEntity())
                    .ToList();
                    break;
            }
        };

        if (BaseEntity.AccessHistory != null)
        {
            AccessHistory = new ObservableCollection<ShortcutAccessModel>(BaseEntity.AccessHistory.Select(_ => new ShortcutAccessModel(_)));
        }

        _accessHistory.CollectionChanged += (c, args) =>
        {
            switch (args.Action)
            {
                case System.Collections.Specialized.NotifyCollectionChangedAction.Add:
                    foreach (var item in args.NewItems)
                    {
                        if (item is ShortcutAccessModel access)
                        {
                            BaseEntity.AccessHistory.Add(access.GetBaseEntity());
                        }
                    }
                    break;
                case System.Collections.Specialized.NotifyCollectionChangedAction.Remove:
                    foreach (var item in args.OldItems)
                    {
                        if (item is ShortcutAccessModel access)
                        {
                            var result = BaseEntity.AccessHistory.Remove(access.GetBaseEntity());
                        }
                    }
                    break;
                default:
                    BaseEntity.AccessHistory = AccessHistory.Select(_ => _.GetBaseEntity()).ToList();
                    break;
            }
        };
    }

    public override void Merge(ObservableValidator source)
    {
        if (source is ShortcutModel model)
        {
            Merge(model);
        }
    }

    public void Merge(ShortcutModel source)
    {
        if (source != null)
        {
            Id = source.Id;
            Name = source.Name;
            Info = source.Info;
            ProcessId = source.ProcessId;
            ParentId = source.ParentId;
            LastModified = source.LastModified;
        }
    }

    public override void NonEmptyMerge(ObservableValidator source)
    {
        if (source is ShortcutModel model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(ShortcutModel source)
    {
        if (source != null)
        {
            Id = Extensions.NonNullUpdate(Id, source.Id);
            Name = Extensions.NonNullUpdate(Name, source.Name);
            Info = Extensions.NonNullUpdate(Info, source.Info);
            ProcessId = Extensions.NonNullUpdate(ProcessId, source.ProcessId);
            ParentId = Extensions.NonNullUpdate(ParentId, source.ParentId);
            LastModified = Extensions.NonNullUpdate(LastModified, source.LastModified);
        }
    }

    public override bool IsEqual(BaseModel item)
    {
        if (item is ShortcutModel shortcut)
        {
            return Id == shortcut.Id
            && ParentId == shortcut.ParentId
            && Info == shortcut.Info
            && Name == shortcut.Name
            && ProcessId == shortcut.ProcessId
            && (Shortcuts?.All(child => child.Equals(
                shortcut.Shortcuts?.Where(child2 => child.Id == child2.Id).FirstOrDefault() ?? null)) ?? Shortcuts == shortcut.Shortcuts);
        }
        else
        {
            return false;
        }
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
