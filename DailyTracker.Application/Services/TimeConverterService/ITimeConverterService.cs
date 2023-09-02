namespace DailyTracker.Application.Services;

public interface ITimeConverterService
{
    double GetMinutes(string StringDateTime);
    string GetString(double minutes);
}