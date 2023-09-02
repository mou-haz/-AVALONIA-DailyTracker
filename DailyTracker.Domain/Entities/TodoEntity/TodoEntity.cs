using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Domain;

public partial class TodoEntity : BaseCompletableEntity, IHaveMany<CheckpointEntity>
{
    public TodoEntity() : base(DateTime.Now, null)
    {
        if (StartDate == default)
        {
            StartDate = DateTime.Now;
        }

        if (AddedDate == default)
        {
            AddedDate = DateTime.Now;
        }
    }

    private TodoEntity(string duefrom, string dueto, string category, string todo, DateTime added_date, DateTime start_date, DateTime dueDate, DateTime? doneDate, double duration, string notes, ICollection<CheckpointEntity> checkpointsList, long? id = null, DateTime? lastModified = null)
    : base(dueDate, doneDate, id, lastModified)
    {
        Duefrom = duefrom;
        Dueto = dueto;
        Category = category;
        Todo = todo;
        AddedDate = added_date;
        StartDate = start_date;
        Duration = duration;
        Notes = notes;
        Checkpoints = checkpointsList;
    }

    public override void UpdateId(long? id = null)
    {
        base.UpdateId(id);

        foreach (var _checkpoint in Checkpoints)
        {
            _checkpoint.TodoId = Id;
        }
    }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "مطلوب من")]
    public string Duefrom { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "الجهة المستحقة")]
    public string Dueto { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "التصنيف")]
    public string Category { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "المهمة المطلوبة")]
    public string Todo { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "موعد الإضافة")]
    public DateTime AddedDate { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "موعد البداية")]
    public DateTime StartDate { get; set; }

    [Aggregator(AggregateTypes.Sum)]
    [Display(Name = "المدة المستغرقة")]
    public double Duration { get; set; }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "الملاحظات")]
    public string Notes { get; set; }

    private ICollection<CheckpointEntity> _checkpoints;

    [Display(Name = "النقاط الفاصلة")]
    public ICollection<CheckpointEntity> Checkpoints
    {
        get => _checkpoints ??= new List<CheckpointEntity>();
        set => _checkpoints = value;
    }

    [Projectable]
    public string CheckpointsSummary => string.Join("\n", Checkpoints.OrderBy(_ => _.CheckpointStartdate).Select(_ => _.Name));

    ICollection<CheckpointEntity> IHaveMany<CheckpointEntity>.Children
    {
        get => Checkpoints;
        set => Checkpoints = value;
    }

    public override void Merge(BaseEntity source)
    {
        if (source is TodoEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(TodoEntity source)
    {
        if (source == null)
        {
            return;
        }

        Checkpoints.Clear();

        UpdateId(source.Id);
        Duefrom = source.Duefrom;
        Dueto = source.Dueto;
        Category = source.Category;
        Todo = source.Todo;
        AddedDate = source.AddedDate;
        DueDate = source.DueDate;
        DoneDate = source.DoneDate;
        StartDate = source.StartDate;
        LastModified = source.LastModified;
        Duration = source.Duration;
        Notes = source.Notes;
        
        foreach (var checkpoint in source.Checkpoints)
        {
            Checkpoints.Add(checkpoint);
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is TodoEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    private void NonEmptyUpdate(TodoEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            Duefrom = Extensions.NonNullUpdate(Duefrom, source.Duefrom);
            Dueto = Extensions.NonNullUpdate(Dueto, source.Dueto);
            Category = Extensions.NonNullUpdate(Category, source.Category);
            Todo = Extensions.NonNullUpdate(Todo, source.Todo);
            AddedDate = Extensions.NonNullUpdate(AddedDate, source.AddedDate);
            DueDate = Extensions.NonNullUpdate(DueDate, source.DueDate);
            DoneDate = Extensions.NonNullUpdate(DoneDate, source.DoneDate);
            StartDate = Extensions.NonNullUpdate(StartDate, source.StartDate);
            LastModified = Extensions.NonNullUpdate(LastModified, source.LastModified);
            Duration = Extensions.NonNullUpdate(Duration, source.Duration);
            Notes = Extensions.NonNullUpdate(Notes, source.Notes);

            Checkpoints.Clear();
            if (source.Checkpoints.SafeCount() > 0)
            {
                foreach (var checkpoint in source.Checkpoints)
                {
                    Checkpoints.Add(checkpoint);
                }
            }
        }
    }

    public static TodoEntity Create(string duefrom, string dueto, string category, string todo, DateTime added_date, DateTime start_date, DateTime dueDate, DateTime? doneDate, double duration, string notes, ICollection<CheckpointEntity> checkpointsList)
    {
        return new(duefrom, dueto, category, todo, added_date, start_date, dueDate, doneDate, duration, notes, checkpointsList);
    }

    public override bool Equals(object obj)
    {
        return obj is TodoEntity _toCompare
            && Id == _toCompare.Id
            && Dueto == _toCompare.Dueto
            && Duefrom == _toCompare.Duefrom
            && Category == _toCompare.Category
            && Todo == _toCompare.Todo
            && DueDate.NearlyEquals(_toCompare.DueDate)
            && StartDate.NearlyEquals(_toCompare.StartDate)
            && DoneDate.NearlyEquals(_toCompare.DoneDate)
            && Notes == _toCompare.Notes
            && Checkpoints.HaveSimilarItems(_toCompare.Checkpoints);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}