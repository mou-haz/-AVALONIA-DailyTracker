namespace DailyTracker.Application.ViewModels;

public interface IActivationInfo
{
    object EntryArgs { get; set; }
    Type EntryViewModel { get; set; }
}