namespace DailyTracker.Application.DomainOperations;

internal sealed class GetTodosAppointmentsStreamQueryHandler : IStreamRequestHandler<GetTodosAppointmentsStreamQuery, Appointment>
{
    private readonly IEntityRepository<TodoEntity> _todosRepository;

    public GetTodosAppointmentsStreamQueryHandler(IEntityRepository<TodoEntity> todosRepository)
    {
        _todosRepository = todosRepository;
    }

    public IAsyncEnumerable<Appointment> Handle(GetTodosAppointmentsStreamQuery query, CancellationToken cancellationToken)
    {
        return _todosRepository.GetAsEnumerableAsync(
            new SelectorRequestConfig<TodoEntity, Appointment>(
                _ => _.GetTodoAsAppointment(),
                query.RequestConfig.Where,
                query.RequestConfig.OrderBy,
                query.RequestConfig.OrderByDesc,
                query.RequestConfig.Skip,
                query.RequestConfig.Take,
                query.RequestConfig.AdditionalConfig));
    }
}