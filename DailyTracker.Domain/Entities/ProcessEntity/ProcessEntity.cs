using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Domain;
public class ProcessEntity : BaseAuditableEntity,IHaveMany<ShortcutEntity>
{
    public ProcessEntity() { }

    private ProcessEntity(string name, string processname, ProcessOutput noOutput, long? id = null, DateTime? lastModified = null)
        : base(id, lastModified)
    {
        Name = name;
        Processname = processname;
        NoOutput = noOutput;
    }

    [Display(Name = "الاسم")]
    public string Name { get; set; }
    
    [Display(Name = "اسم العملية")]
    public string Processname { get; set; }

    [Display(Name = "إخفاء")]
    public ProcessOutput NoOutput { get; set; }

    public virtual ICollection<ShortcutEntity> Shortcuts { get; set; }
    ICollection<ShortcutEntity> IHaveMany<ShortcutEntity>.Children
    {
        get => Shortcuts;
        set => Shortcuts = value;
    }

    public override void Merge(BaseEntity source)
    {
        if (source is ProcessEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(ProcessEntity source)
    {
        if (source != null)
        {
            UpdateId(source.Id);
            Name = source.Name;
            Processname = source.Processname;
            NoOutput = source.NoOutput;
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is ProcessEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(ProcessEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            Name = Extensions.NonNullUpdate(Name, source.Name);
            Processname = Extensions.NonNullUpdate(Processname, source.Processname);
            NoOutput = Extensions.NonNullUpdate(NoOutput, source.NoOutput);
        }
    }

    public static ProcessEntity Create(string name, string processname, ProcessOutput noOutput)
    {
        return new(name, processname, noOutput);
    }

    public override bool Equals(object obj)
    {
        return obj is ProcessEntity _toCompare
               && Id == _toCompare.Id
               && Name == _toCompare.Name
               && Processname == _toCompare.Processname
               && NoOutput == _toCompare.NoOutput;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}