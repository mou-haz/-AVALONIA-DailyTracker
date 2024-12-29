using Avalonia.Controls.Utils;

namespace DailyTracker.Controls;

public sealed class SuggestionChoosenArgs(object? selectedItem)
{
    public object? SelectedItem { get; } = selectedItem;
}

public class CustomAutoCompleteBox : AutoCompleteBox
{
    protected override Type StyleKeyOverride { get; } = typeof(AutoCompleteBox);
    
    public event EventHandler<SuggestionChoosenArgs>? SuggestionChoosen;

    protected override ISelectionAdapter? GetSelectionAdapterPart(INameScope nameScope)
    {
        if (SelectionAdapter is not null)
        {
            SelectionAdapter.SelectionChanged -= OnSelectionAdapterItemSelected;
        }

        var result = base.GetSelectionAdapterPart(nameScope);
        if (result is not null)
        {
            result.SelectionChanged += OnSelectionAdapterItemSelected;
        }

        return result;
    }

    private void OnSelectionAdapterItemSelected(object? sender, SelectionChangedEventArgs e)
    {
        SuggestionChoosen?.Invoke(this, new(SelectionAdapter?.SelectedItem));
    }
}