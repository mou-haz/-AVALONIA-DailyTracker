namespace DailyTracker.Controls;

public sealed class SuggestionChoosenArgs(object? selectedItem)
{
    public object? SelectedItem { get; } = selectedItem;
}