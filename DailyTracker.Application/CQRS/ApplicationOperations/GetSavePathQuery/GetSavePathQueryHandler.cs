using DailyTracker.Application.Services;

namespace DailyTracker.Application.ApplicationOperations;
internal sealed class GetSavePathQueryHandler : IQueryHandler<GetSavePathQuery,Result<string>>
{
    private readonly IBackupService _backupService;

    public GetSavePathQueryHandler(IBackupService backupService)
    {
        _backupService = backupService;
    }

    public async Task<Result<string>> Handle(GetSavePathQuery request, CancellationToken cancellationToken)
    {
        return await _backupService.GetBackupSavePath(cancellationToken).ConfigureAwait(false);
    }
}