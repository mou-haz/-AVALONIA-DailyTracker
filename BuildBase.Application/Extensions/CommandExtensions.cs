using System.Windows.Input;

namespace DailyTracker.Base.Application;

public static class CommandExtensions
{
    public static IRelayCommand GetCancellationCommand(this CancellationTokenSource tokenSource)
    {
        return new RelayCommand(tokenSource.Cancel);
    }

    public static void TryExecute(this ICommand command, object parameter = null)
    {
        if (command != null)
        {
            if (command.CanExecute(parameter))
            {
                command.Execute(parameter);
            }
        }
    }

    public static async Task TryExecuteAsync(this IAsyncRelayCommand command, object parameter = null)
    {
        if (command == null || !command.CanExecute(parameter))
        {
            return;
        }

        await command.ExecuteAsync(parameter).ConfigureAwait(false);
    }
}
