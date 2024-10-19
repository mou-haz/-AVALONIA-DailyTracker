using Avalonia.Controls.Models.TreeDataGrid;

namespace DailyTracker.Controls;

public class AutoCompleteColumn<TModel>(
    object? header,
    Expression<Func<TModel, string>> getter,
    string? boundPropertyName = null,
    Func<string, string, IAsyncEnumerable<object>>? suggestionSource = null,
    Action<TModel, string>? setter = null,
    GridLength? width = null,
    TextColumnOptions<TModel>? options = null)
    : TextColumn<TModel, string>(header, getter, setter, width, options) where TModel : class
{
    public override ICell CreateCell(IRow<TModel> row)
    {
        return new AutoCompleteCell(CreateBindingExpression(row.Model), Binding.Write is null, Options,
            BoundPropertyName,
            SuggestionSource);
    }

    public string? BoundPropertyName { get; } = boundPropertyName;
    public Func<string, string, IAsyncEnumerable<object>>? SuggestionSource { get; } = suggestionSource;
}