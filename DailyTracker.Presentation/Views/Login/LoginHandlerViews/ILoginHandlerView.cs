using DailyTracker.Application.Login;
using DailyTracker.Base.Application.Services.LoginService.LoginArguments;

namespace DailyTracker.Views;
internal interface ILoginHandlerView
{
    IRelayCommand<ILoginArgument> LoginCommand { get; set; }
    LoginStates LoginState { get; set; }

    Task TryLogin(CancellationToken cancellationToken = default);
}