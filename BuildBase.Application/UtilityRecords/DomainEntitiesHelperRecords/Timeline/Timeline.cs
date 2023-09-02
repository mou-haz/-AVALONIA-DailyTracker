namespace DailyTracker.Base.Application;

public sealed record Timeline(
    int id ,
    DateTime date,
    string Title ,
    string Mission,
    string DueTo ,
    string Category);