namespace DailyTracker.Application.DomainOperations;

internal sealed class RunShortcutCommandHandler : ICommandHandler<RunShortcutCommand>
{
    private readonly IEntityRepository<ShortcutEntity> _shortcutRepository;
    private readonly IEntityRepository<ShortcutAccessEntity> _shortcutAccessRepository;

    public RunShortcutCommandHandler(IEntityRepository<ShortcutEntity> shortcutRepository, IEntityRepository<ShortcutAccessEntity> shortcutAccessRepository)
    {
        _shortcutRepository = shortcutRepository;
        _shortcutAccessRepository = shortcutAccessRepository;
    }

    public async Task Handle(RunShortcutCommand request, CancellationToken cancellationToken)
    {
        Guard.IsNotNull(request.ShortcutId);
        Guard.IsGreaterThan(request.ShortcutId, 0);

        var access = new ShortcutAccessEntity()
        {
            ShortcutId = request.ShortcutId,
            Datetime = DateTime.Now,
        };

        await _shortcutAccessRepository.Insert(access, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var _shortcut = await _shortcutRepository.GetSingleByKey(
            new BaseRequestConfig<ShortcutEntity>(
                Where: _ => _.Id == request.ShortcutId,
                AdditionalConfig: new ShortcutAdditionalConfig(GetAsTree:false,IncludeProcess:true))
            ,cancellationToken)
            .ConfigureAwait(false);
        
        if (_shortcut == null || _shortcut.Process == null) 
        {
            return; 
        }

        var _process = _shortcut.Process;

        var processInfo = ExecuteProcess(
                   _process.Processname,
                   _shortcut.Info,
                   _process.NoOutput == ProcessOutput.NoWindow);

        var App = Process.Start(processInfo);

        App.WaitForExit(2000);
    }

    private static ProcessStartInfo ExecuteProcess(string processName, string Args, bool noWindow, string path = "")
    {
        var processInfo = new ProcessStartInfo(processName, Args)
        {
            WorkingDirectory = path == "" ? Environment.CurrentDirectory : path,
            CreateNoWindow = noWindow,
            UseShellExecute = true
        };
        return processInfo;
    }
}