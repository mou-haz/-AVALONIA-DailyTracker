namespace DailyTracker.Application.Services;

public interface IActivationService
{
    Task ActivateAsync(object activationArgs);
}