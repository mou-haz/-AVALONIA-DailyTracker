namespace DailyTracker.Application.Services;

public interface ILoginService
{
    bool IsAuthenticated { get; set; }

    Task<Result<bool>> SignInWithPasswordAsync(string password,CancellationToken cancellationToken = default);

    Task<Result<bool>> SignInWithWindowsHelloAsync();

    void Logoff();
    Task<bool> IsWindowsHelloEnabledAsync();
    bool IsWindowsHelloEnabled();
}
