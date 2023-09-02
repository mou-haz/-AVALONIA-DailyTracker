using System.Runtime.CompilerServices;

namespace DailyTracker.Application.DomainOperations;

internal sealed class GetTotalAppointmentsStreamQueryHandler : IStreamRequestHandler<GetTotalAppointmentsStreamQuery, Appointment>
{
    private readonly IEntityRepository<TodoEntity> _todosRepository;
    private readonly IMediator _mediator;

    public GetTotalAppointmentsStreamQueryHandler(IMediator mediator, IEntityRepository<TodoEntity> todosRepository)
    {
        _todosRepository = todosRepository;
        _mediator = mediator;
    }

    public async IAsyncEnumerable<Appointment> Handle(GetTotalAppointmentsStreamQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var todosResult = _todosRepository.GetAsEnumerableAsync(
            new SelectorRequestConfig<TodoEntity, Appointment>(
                _ => _.GetTodoAsAppointment(),
                query.RequestConfig.Where,
                query.RequestConfig.OrderBy,
                query.RequestConfig.OrderByDesc,
                query.RequestConfig.Skip,
                query.RequestConfig.Take,
                query.RequestConfig.AdditionalConfig),
            false);

        //don't use outer todo as it won't be translated
        var checkpointResult = _todosRepository
            .GetAsEnumerableAsync(
            new SelectorRequestConfig<TodoEntity, IEnumerable<Appointment>>(
                todo => todo.Checkpoints.Select(check => check.GetAppointmentFromCheckpoint(check.Todo.Category)),
                query.RequestConfig.Where,
                query.RequestConfig.OrderBy,
                query.RequestConfig.OrderByDesc,
                query.RequestConfig.Skip,
                query.RequestConfig.Take,
                new TodoAdditionalConfig(IncludeCheckpoints: true)),
            false)
            .SelectMany(_ => _.ToAsyncEnumerable());

        await foreach (var _appointment in todosResult.Concat(checkpointResult).WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            yield return _appointment;
        }
    }
}