namespace DailyTracker.Base.Application.Messages;

public sealed class AuthencationUpdatedMessage : ValueChangedMessage<bool>
{
    public AuthencationUpdatedMessage(bool isAuthenticated)
        : base(isAuthenticated) { }

}
