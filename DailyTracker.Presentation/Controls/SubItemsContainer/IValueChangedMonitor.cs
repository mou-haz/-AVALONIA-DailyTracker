namespace DailyTracker.Controls;

public interface IValueChangedMonitor
{
    ICommand RegisterCommand { get; }
}