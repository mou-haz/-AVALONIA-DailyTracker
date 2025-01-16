using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;
using DailyTracker.Base.Application.Utilities.SuggestionsHelpers;

namespace DailyTracker.Controls;

public class TreeDataGridAutoCompleteCell : TreeDataGridTextCell
{

    public static readonly DirectProperty<TreeDataGridAutoCompleteCell, string?> BoundPropertyNameProperty =
        AvaloniaProperty.RegisterDirect<TreeDataGridAutoCompleteCell, string?>(
            nameof(BoundPropertyName),
            o => o.BoundPropertyName,
            (o, v) => o.BoundPropertyName = v);

    public static readonly DirectProperty<TreeDataGridAutoCompleteCell, IEntitySuggestionsHelper?>
        SuggestionSourceProperty =
            AvaloniaProperty.RegisterDirect<TreeDataGridAutoCompleteCell, IEntitySuggestionsHelper?>(
                nameof(SuggestionSource),
                o => o.SuggestionSource,
                (o, v) => o.SuggestionSource = v);

    private string? _boundPropertyName;

    public string? BoundPropertyName
    {
        get => _boundPropertyName;
        set => SetAndRaise(BoundPropertyNameProperty, ref _boundPropertyName, value);
    }

    private IEntitySuggestionsHelper? _suggestionSource;

    public IEntitySuggestionsHelper? SuggestionSource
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