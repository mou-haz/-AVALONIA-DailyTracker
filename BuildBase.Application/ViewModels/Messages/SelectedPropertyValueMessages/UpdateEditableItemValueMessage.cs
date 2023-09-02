namespace DailyTracker.Base.Application.Messages;

public sealed record UpdateEditableItemValueMessage(string SelectedProperty = "", object SelectedValue = null);
