namespace DailyTracker.Application.DomainOperations;
internal sealed class GetDistinctTodoQueryHandler : GetDistinctEntityQueryHandler<TodoEntity>
{
    public GetDistinctTodoQueryHandler(IEntityRepository<TodoEntity> entitiesRepository) 
        : base(entitiesRepository)
    {
    }

    public async override Task<TodoEntity> Handle(GetDistinctEntityQuery<TodoEntity> query, CancellationToken cancellationToken)
    {
        var distinctEntity = await base.Handle(query, cancellationToken).ConfigureAwait(false);

        //Query compatible with SQLite,MySQL and other providers (TODO: check)
        var Similars = await _entitiesRepository.QueryAsync<string>(
            $@"
                    with tempTable As (
                    SELECT DISTINCT checkpoints.{nameof(CheckpointEntity.Name)}, 
                                    todos.{nameof(TodoEntity.Id)} from Todos
                    LEFT OUTER JOIN checkpoints on 
                          Todos.{nameof(TodoEntity.Id)} = checkpoints.{nameof(CheckpointEntity.TodoId)}
                    
                    WHERE Todos.{query.PropertyName} = @{nameof(query.Value)})

                    SELECT b1.{nameof(CheckpointEntity.Name)} from (SELECT DISTINCT {nameof(CheckpointEntity.Name)} from tempTable) b1 where not EXISTS (
                            SELECT b2.{nameof(TodoEntity.Id)} from (SELECT DISTINCT {nameof(TodoEntity.Id)} from tempTable) b2 WHERE not EXISTS (
                                    SELECT * from tempTable t1 WHERE t1.{nameof(CheckpointEntity.Name)} = b1.{nameof(CheckpointEntity.Name)} and t1.{nameof(TodoEntity.Id)} = b2.{nameof(TodoEntity.Id)}));
                ", new { query.Value })
            .ConfigureAwait(false);

        if (Similars?.Any() ?? false)
        {
            distinctEntity.Checkpoints =
                Similars
                .Select(similar => CheckpointEntity.Create(
                    distinctEntity.Id,
                    similar,
                    distinctEntity.StartDate,
                    distinctEntity.StartDate))
                .ToList();
        }

        return distinctEntity;
    }
}
