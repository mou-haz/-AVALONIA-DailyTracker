namespace DailyTracker.Base.Application.Messages;

public sealed class RecentCountChangedMessage : ValueChangedMessage<int>
{
    public RecentCountChangedMessage(int recentCount)
        : base(recentCount) { }
}
