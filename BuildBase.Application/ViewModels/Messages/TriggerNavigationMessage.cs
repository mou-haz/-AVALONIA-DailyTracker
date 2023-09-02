namespace DailyTracker.Base.Application.Messages;
public sealed record TriggerNavigationMessage(Type ViewModelType, object NavigationArgument, object ListDataNavigationItem = null); 
