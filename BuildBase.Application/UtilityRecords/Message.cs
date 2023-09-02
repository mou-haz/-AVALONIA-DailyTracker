namespace DailyTracker.Base.Application;

public sealed record MessageStruct(string Message, string Title = "", MessageType Type = MessageType.Information)
{
    public bool Equals(MessageStruct obj) =>
        obj.Type == Type && obj.Message == Message;

    public override int GetHashCode() => HashCode.Combine(Type,Title).GetHashCode();
}
