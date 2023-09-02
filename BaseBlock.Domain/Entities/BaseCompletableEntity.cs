using System.ComponentModel.DataAnnotations;

namespace DailyTracker.Base.Domain.Entities;
public abstract class BaseCompletableEntity : BaseAuditableEntity, IBaseCompletableEntity
{
    public BaseCompletableEntity(DateTime dueDate, DateTime? doneDate, long? id = null, DateTime? lastModified = null)
        : base(id, lastModified)
    {
        DueDate = dueDate;
        DoneDate = doneDate;
    }

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "موعد الاستحقاق")]
    public DateTime DueDate
    {
        get; set;
    }

    public string DueDateAsString => DueDate.ToString("hh:mm tt - yy MMM dd ddd");

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "موعد الإنهاء الفعلي")]
    public DateTime? DoneDate
    {
        get; set;
    } = null;

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "تم الانتهاء منه")]
    [Projectable]
    public bool Done => DoneDate.HasValue;

    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "مطلوب")] 
    [Projectable]
    public bool Required => !DoneDate.HasValue && DateTime.Now >= DueDate;

    [Projectable]
    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "غير مطلوب")] 
    public bool NotRequired => !Required;
        //Done || (!DoneDate.HasValue && DateTime.Now < DueDate);

    [Projectable]
    [Aggregator(AggregateTypes.Count)]
    [Display(Name = "الحالة")]
    public CompletionState CompletionState =>
        (NotRequired && Done)
        ? CompletionState.CompletedDone :
        ((NotRequired && !Done)
        ? CompletionState.CompletedNotDone :
        ((Required && Done)
        ? CompletionState.NotCompletedDone
        : CompletionState.NotCompletedNotDone));
    //? CompletionState.NotCompletedNotDone
    //: CompletionState.NotCompletedDone));

}
