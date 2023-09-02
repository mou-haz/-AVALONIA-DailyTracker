namespace DailyTracker.Application.DomainOperations;

internal sealed class UpdateUserPasswordHandler : ICommandHandler<UpdateUserPassword>
{
    private readonly IEntityRepository<SettingsEntity> _settingsRepository;

    public UpdateUserPasswordHandler(IEntityRepository<SettingsEntity> settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public async Task Handle(UpdateUserPassword request, CancellationToken cancellationToken)
    {
        Guard.IsNotNullOrWhiteSpace(request.NewPassword);
        Guard.IsNotNullOrWhiteSpace(request.SerialNumber);

        await _settingsRepository.Update(
                new BaseRequestConfig<SettingsEntity>()
                {
                    Where = s => s.SerialNumber == request.SerialNumber
                },
                new PropertyCallExpressions<SettingsEntity>()
                .AddPropertyCall(_ => _.HashedMainpassword, HelperMethods.RfcDerivedEncrypt(request.NewPassword)),
                cancellationToken)
            .ConfigureAwait(false);
    }
}