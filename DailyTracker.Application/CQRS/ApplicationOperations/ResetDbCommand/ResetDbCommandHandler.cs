using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;

namespace DailyTracker.Application.ApplicationOperations;
internal sealed class ResetDbCommandHandler : IQueryHandler<ResetDbCommand, Result>
{
    private readonly IDataStorage dataStorage;

    public ResetDbCommandHandler(IDataStorage dataStorage)
    {
        this.dataStorage = dataStorage;
    }

    public async Task<Result> Handle(ResetDbCommand request, CancellationToken cancellationToken)
    {
        await dataStorage.ResetAsync(cancellationToken).ConfigureAwait(false);
        return Result.Ok();
    }
}