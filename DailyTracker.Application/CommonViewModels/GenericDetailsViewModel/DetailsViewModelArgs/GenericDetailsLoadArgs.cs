namespace DailyTracker.Application.ViewModels;

public class GenericDetailsLoadArgs
{
    public static GenericDetailsLoadArgs CreateDefault() => new();

    public long? modelId { get; set; }

    public bool IsNew => modelId is null;
}