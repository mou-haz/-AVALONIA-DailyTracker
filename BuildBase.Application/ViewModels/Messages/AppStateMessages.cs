namespace DailyTracker.Base.Application.Messages;

public sealed class AppInitializedMessage : ValueChangedMessage<bool>
{
    public AppInitializedMessage(bool isInitialized)
        : base(isInitialized) { }
}
