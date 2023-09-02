using DailyTracker.Base.Domain.Helpers;
using Microsoft.VisualBasic;

namespace DailyTracker.Domain;

public partial class CheckpointEntity : BaseAuditableEntity, IHaveOne<TodoEntity>
{
    public CheckpointEntity() { }

    private CheckpointEntity(long todoId, string name, DateTime checkpointStartdate, DateTime? checkpointDonedate,long? Id = null,DateTime? lastModified = null)
    {
        TodoId = todoId;
        Name = name;
        CheckpointStartdate = checkpointStartdate;
        CheckpointDonedate = checkpointDonedate;
    }

    public TodoEntity Todo { get; set; }
    public long TodoId { get; set; }
    
    [Display(Name = "الاسم")]
    public string Name { get; set; }
    
    [Display(Name = "تاريخ بداية النقطة الفاصلة")]
    public DateTime CheckpointStartdate { get; set; }
    
    [Display(Name = "تاريخ نهاية النقطة الفاصلة")]
    public DateTime? CheckpointDonedate { get; set; }

    [Projectable]
    public long? GetParentId() => TodoId;

    long? IHaveOne<TodoEntity>.SetParentId(long? Id) => TodoId = Id.GetValueOrDefault();

    public override void Merge(BaseEntity source)
    {
        if (source is CheckpointEntity model)
        {
            Merge(model);
        }
    }

    public void Merge(CheckpointEntity source)
    {
        if (source != null)
        {
            UpdateId(source.Id);
            TodoId = source.TodoId;
            Name = source.Name;
            CheckpointStartdate = source.CheckpointStartdate;
            CheckpointDonedate = source.CheckpointDonedate;
        }
    }

    public override void NonEmptyMerge(BaseEntity source)
    {
        if (source is CheckpointEntity model)
        {
            NonEmptyUpdate(model);
        }
    }

    public void NonEmptyUpdate(CheckpointEntity source)
    {
        if (source != null)
        {
            UpdateId(Extensions.NonNullUpdate(Id, source.Id));
            TodoId = Extensions.NonNullUpdate(TodoId, source.TodoId);
            Name = Extensions.NonNullUpdate(Name, source.Name);
            CheckpointStartdate = Extensions.NonNullUpdate(CheckpointStartdate, source.CheckpointStartdate);
            CheckpointDonedate = Extensions.NonNullUpdate(CheckpointDonedate, source.CheckpointDonedate);
        }
    }

    public static CheckpointEntity Create(long todoId, string name, DateTime check_Startdate, DateTime? check_Donedate)
    {
        return new(todoId, name, check_Startdate, check_Donedate);
    }

    public override bool Equals(object obj)
    {
        return obj is CheckpointEntity _toCompare
            && Id == _toCompare.Id
            && TodoId == _toCompare.TodoId
            && Name == _toCompare.Name
            && CheckpointStartdate.NearlyEquals(_toCompare.CheckpointStartdate)
            && CheckpointDonedate.NearlyEquals(_toCompare.CheckpointDonedate);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}