using System.Reactive.Subjects;
using Avalonia.Controls.Models;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Data;
using DailyTracker.Base.Application.Utilities.SuggestionsHelpers;

namespace DailyTracker.Controls;

public class AutoCompleteCell : TextCell<string>
{
    public AutoCompleteCell(string value) : base(value)
    {
    }

    public AutoCompleteCell(ISubject<BindingValue<string>> binding,
        bool isReadOnly,
        ITextCellOptions? options = null,
        string? boundPropertyName = null,
        IEntitySuggestionsHelper? suggestionSource = null) : base(binding, isReadOnly, options)
    {
        BoundPropertyName = boundPropertyName;
        SuggestionSource = suggestionSource;
    }
    
    public string? BoundPropertyName { get; }
    public IEntitySuggestionsHelper? SuggestionSource { get; }
}