namespace DailyTracker.Application.DomainOperations;

internal sealed record GetTodosAppointmentsStreamQuery(BaseRequestConfig<TodoEntity> RequestConfig) : IStreamRequest<Appointment>;