namespace DailyTracker.Base.Application.Messages;

public sealed record AddTabMessage(Type ViewModelType,string Label, object NavigationArgument);