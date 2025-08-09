//using System.Threading;
//using DailyTracker.Base.Application.Services.CloudBackup;
//using DailyTracker.Base.Application.Services.NotificationService;

//namespace DailyTracker.Services.CredentialService;

//public class CredentialService(IDispatcherService dispatcherService) : ICredentialService
//{
//    private static Func<string, string, CancellationToken, ValueTask>? _credentialSaver;
//    private static Func<string, CancellationToken, ValueTask<string>>? _credentialRetriver;

//    public static void UpdateCredentialSaver(Func<string, string, CancellationToken, ValueTask>? credentialSaver)
//    {
//        _credentialSaver = credentialSaver;
//    }

//    public static void UpdateCredentialSaver(Func<string, CancellationToken, ValueTask<string>>? credentialRetriver)
//    {
//        _credentialRetriver = credentialRetriver;
//    }

//    public ValueTask<string> GetCredentialAsync(string Key, CancellationToken cancellationToken) => _credentialRetriver?.Invoke(Key, cancellationToken) ?? ValueTask.FromResult(string.Empty);
//    public ValueTask SaveCredentialAsync(string Key, string Value, CancellationToken cancellationToken) => _credentialSaver?.Invoke(Key, Value, cancellationToken) ?? ValueTask.CompletedTask;
//}