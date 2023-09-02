namespace DailyTracker.Base.Application.Messages;

public sealed record SelectedPropValChangedMessage(object SelectedValue, string SelectedProperty = "");
