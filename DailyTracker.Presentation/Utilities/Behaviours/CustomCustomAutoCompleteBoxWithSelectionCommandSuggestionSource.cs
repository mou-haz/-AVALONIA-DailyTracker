using System.Buffers;
using DailyTracker.Base.Application.Suggestions;
using DailyTracker.Base.Domain.Common.Collections.Observable;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Styles;

public sealed class CustomAutoCompleteBoxWithSelectionCommandSuggestionSource : Behavior<CustomAutoCompleteBox>
{
    #region BoundPropertyName

    public string BoundPropertyName
    {
        get => GetValue(BoundPropertyNameProperty);
        set => SetValue(BoundPropertyNameProperty, value);
    }

    public static readonly StyledProperty<string> BoundPropertyNameProperty =
        AvaloniaProperty.Register<CustomAutoCompleteBoxWithSelectionCommandSuggestionSource, string>(
            nameof(BoundPropertyName), defaultValue: string.Empty);

    #endregion

    #region SelectPropertyCommand

    public ICommand? SelectPropertyCommand
    {
        get => GetValue(SelectPropertyCommandProperty);
        set => SetValue(SelectPropertyCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand?> SelectPropertyCommandProperty =
        AvaloniaProperty.Register<CustomAutoCompleteBoxWithSelectionCommandSuggestionSource, ICommand?>(
            nameof(SelectPropertyCommand));

    #endregion

    #region SuggestionSource

    public IEntitySuggestionsHelper? SuggestionSource
    {
        get => GetValue(SuggestionSourceProperty);
        set => SetValue(SuggestionSourceProperty, value);
    }

    public static readonly StyledProperty<IEntitySuggestionsHelper?> SuggestionSourceProperty =
        AvaloniaProperty
            .Register<CustomAutoCompleteBoxWithSelectionCommandSuggestionSource, IEntitySuggestionsHelper?>(
                nameof(SuggestionSource));

    #endregion

    protected override void OnAttached()
    {
        base.OnAttached();

        if (AssociatedObject is null)
        {
            return;
        }

        //Populator already did it.
        AssociatedObject.ItemFilter = static (value, item) => true;
        //{
        //    return string.IsNullOrWhiteSpace(value)
        //        ? string.IsNullOrWhiteSpace(item as string)
        //        : (item as string)?.ContainsAny(SearchValues.Create(
        //                [value, .. value.ToLower().GetKeyboardLayouts()],
        //                StringComparison.OrdinalIgnoreCase)) is true;
        //};
        AssociatedObject.FilterMode = AutoCompleteFilterMode.Custom;

        AssociatedObject.AsyncPopulator = Populator;
        AssociatedObject.MinimumPopulateDelay = TimeSpan.FromSeconds(.15);

        AssociatedObject.SuggestionChoosen += OnSuggestionChosen;
    }

    private async Task<IEnumerable<object>> Populator(string? text, CancellationToken ct) =>
        SuggestionSource is not null
            ? await SuggestionSource.GetSuggestionsStream(BoundPropertyName, text)
                .OrderByDescending(o => o is string strValue ? strValue.Length : 0)
                .ThenBy(o => o)
                .ToArrayAsync(ct)
            : null;

    private void OnSuggestionChosen(object? sender, SuggestionChoosenArgs e)
    {
        if (e.SelectedItem is null)
        {
            return;
        }
        
        AssociatedObject.Text = e.SelectedItem?.ToString();
        SelectPropertyCommand?.TryExecute(BoundPropertyName);
    }

    private async void OnTextChanged(object? sender, TextChangedEventArgs args)
    {
        if (AssociatedObject.ItemsSource is not ObservableRangedCollection<object>)
        {
            AssociatedObject.ItemsSource = new ObservableRangedCollection<object>();
        }

        var _newSource = SuggestionSource is not null && !string.IsNullOrWhiteSpace(BoundPropertyName)
            ? await SuggestionSource.GetSuggestionsStream(BoundPropertyName, AssociatedObject.Text ?? string.Empty)
                .OrderBy(o => o is string strValue ? strValue.Length : 0)
                .ThenBy(o => o)
                .ToArrayAsync()
                .ConfigureAwait(false)
            : Enumerable.Empty<object>();

        await SyncSource().ConfigureAwait(false);

        Task SyncSource()
        {
            if (!Dispatcher.UIThread.CheckAccess())
            {
                return Dispatcher.UIThread.InvokeAsync(SyncSource, DispatcherPriority.Background);
            }

            if (AssociatedObject.ItemsSource is IEnumerable<object> _enumerableSource &&
                !_enumerableSource.SyncWithNewSource(_newSource))
            {
                AssociatedObject.ItemsSource = _newSource;
            }

            return Task.CompletedTask;
        }
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();

        AssociatedObject.TextChanged -= OnTextChanged;
        AssociatedObject.SuggestionChoosen -= OnSuggestionChosen;
    }
}