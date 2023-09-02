using EntityFrameworkCore.Projectables;

namespace DailyTracker.Application;
public static class EntitiesExtensions
{
    [Projectable]
    public static Appointment GetTodoAsAppointment(this TodoEntity source)
            => new(
                source.Id,
                false,
                source.StartDate,
                source.DoneDate.HasValue 
                ? source.DoneDate.Value 
                : DateTime.Now,
                0,
                source.Todo,
                source.Category,
                "",
                "");

    [Projectable]
    public static Appointment GetAppointmentFromCheckpoint(this CheckpointEntity source, string Category = "")
            => new(
                source.Id,
                false,
                source.CheckpointStartdate,
                source.CheckpointDonedate.HasValue ? source.CheckpointDonedate.Value : DateTime.Now,
                0,
                source.Name,
                Category,
                "",
                "");
}