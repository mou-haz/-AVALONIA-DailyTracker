namespace DailyTracker.Application.Services;

public interface IStringTranslator
{
    public object this[string ResourceName] { get; }
}