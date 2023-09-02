namespace DailyTracker.Application.ViewModels;

internal interface ISupportMessageUnitCommunication<T>
{
    int _commonMessageChannelId { get; protected set; }
    
    void Initialize(int commonMessageChannelId)
    {
        _commonMessageChannelId = commonMessageChannelId;
    }
}

internal interface ISupportMessageUnitCommunication : ISupportMessageUnitCommunication<object>
{
}
