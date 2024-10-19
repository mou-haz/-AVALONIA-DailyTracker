using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;

namespace DailyTracker.Controls;

public class TreeDataGridAutoCompleteCell : TreeDataGridTextCell
{
    
    public static readonly DirectProperty<TreeDataGridAutoCompleteCell, string?> BoundPropertyNameProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridAutoCompleteCell, string?>(
            nameof(BoundPropertyName),
            o => o.BoundPropertyName,
            (o, v) => o.BoundPropertyName = v);

    public static readonly DirectProperty<TreeDataGridAutoCompleteCell, Func<string, string, IAsyncEnumerable<object>>?> SuggestionSourceProperty =
        AvaloniaProperty.RegisterDirect <TreeDataGridAutoCompleteCell, Func<string, string, IAsyncEnumerable<object>>?>(
            nameof(SuggestionSource),
            o => o.SuggestionSource,
            (o,v)=> o.SuggestionSource = v);
    
    private string? _boundPropertyName;
    public string? BoundPropertyName
    {
        get => _boundPropertyName;
        set => SetAndRaise(BoundPropertyNameProperty, ref _boundPropertyName, value);
    }

    private  Func<string, string, IAsyncEnumerable<object>>? _suggestionSource;
    public  Func<string, string, IAsyncEnumerable<object>>? SuggestionSource
    {
        get => _suggestionSource;
        set => SetAndRaise(SuggestionSourceProperty, ref _suggestionSource, value);
    }
    
    public override void Realize(
        TreeDataGridElementFactory factory,
        ITreeDataGridSelectionInteraction? selection,
        ICell model,
        int columnIndex,
        int rowIndex)
    {
        if (model is AutoCompleteCell cell)
        {
            BoundPropertyName = cell.BoundPropertyName;
            SuggestionSource = cell.SuggestionSource;
        }
        else
        {
            throw new InvalidOperationException("[TreeDataGridAutoCompleteCell] Invalid cell model.");
        }

        base.Realize(factory, selection, model, columnIndex, rowIndex);
    }
}