namespace DailyTracker.Base.Application.Messages;

public enum LoadingState
{
    Start,
    Update,
    End
}

public sealed class StateReportMessage
{
    public MessageStruct MessageStruct { get; }
    public StateReportMessage(MessageStruct messageStruct)
    {
        MessageStruct = messageStruct;
    }
}

public sealed class LoadingStateMessage
{
    public LoadingItem LoadingItem { get; }
    public LoadingState LoadingState { get; }
    public LoadingStateMessage(LoadingItem loadingItem, LoadingState state)
    {
        LoadingItem = loadingItem;
        LoadingState = state;
    }
}

public sealed class SyncNavigationSelectedItem : ValueChangedMessage<NavigationItem>
{
    public SyncNavigationSelectedItem(NavigationItem item) : base(item) { }
}