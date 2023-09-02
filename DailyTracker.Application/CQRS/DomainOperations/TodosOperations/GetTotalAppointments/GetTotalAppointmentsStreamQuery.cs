namespace DailyTracker.Application.DomainOperations;

internal sealed record GetTotalAppointmentsStreamQuery(BaseRequestConfig<TodoEntity> RequestConfig) : IStreamRequest<Appointment>;