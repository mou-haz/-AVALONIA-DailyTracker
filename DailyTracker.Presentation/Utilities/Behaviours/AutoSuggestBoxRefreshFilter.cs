using Avalonia.Threading;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Base.Domain.Common.ObservableRangedCollection;

namespace DailyTracker.Styles;

public sealed class AutoSuggestBoxWithSelectionCommandSuggestionSource: Behavior<AutoCompleteBox>
{
    #region BoundPropertyName
    public string BoundPropertyName
    {
        get => GetValue(BoundPropertyNameProperty);
        set => SetValue(BoundPropertyNameProperty, value);
    }

    public static readonly StyledProperty<string> BoundPropertyNameProperty = AvaloniaProperty.Register<AutoSuggestBoxWithSelectionCommandSuggestionSource,string>(nameof(BoundPropertyName), defaultValue: null);
    #endregion

    #region SelectPropertyCommand
    public ICommand SelectPropertyCommand
    {
        get => GetValue(SelectPropertyCommandProperty);
        set => SetValue(SelectPropertyCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> SelectPropertyCommandProperty = AvaloniaProperty.Register<AutoSuggestBoxWithSelectionCommandSuggestionSource, ICommand>(nameof(SelectPropertyCommand));
    #endregion

    #region SuggestionSource
    public Func<string, string, IAsyncEnumerable<object>> SuggestionSource
    {
        get => GetValue(SuggestionSourceProperty);
        set => SetValue(SuggestionSourceProperty, value);
    }

    public static readonly StyledProperty<Func<string, string, IAsyncEnumerable<object>>> SuggestionSourceProperty = AvaloniaProperty.Register<AutoSuggestBoxWithSelectionCommandSuggestionSource, Func<string, string, IAsyncEnumerable<object>>>(nameof(SuggestionSource));
    #endregion

    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.AsyncPopulator = Populator;
        AssociatedObject.MinimumPopulateDelay = TimeSpan.FromSeconds(.75);
        
        //AssociatedObject.TextChanged += OnTextChanged;
        AssociatedObject.SelectionChanged += OnSuggestionChosen;
    }

    private async Task<IEnumerable<object>> Populator(string text,CancellationToken ct)
    {
        return await SuggestionSource(BoundPropertyName, AssociatedObject.Text ?? "")
            .OrderBy(_ => _)
            .ToArrayAsync(ct);
    }
    
    private void OnSuggestionChosen(object? sender, SelectionChangedEventArgs e)
    {
        //this in addition to EditableItem.NotifyChanges(SelectedProperty) needed so that even 
        //if full text written before suggestion choosen still works

        AssociatedObject.Text = AssociatedObject.SelectedItem.ToString();
        SelectPropertyCommand.TryExecute(BoundPropertyName);
    }

    private async void OnTextChanged(object? sender, TextChangedEventArgs args)
    {
        if (AssociatedObject.ItemsSource is not ObservableRangedCollection<object> _itemsSource)
        {
            AssociatedObject.ItemsSource = new ObservableRangedCollection<object>() { /*ShouldUseIndividualDelete = true*/ };
        }

        var _newSource = SuggestionSource is not null && !string.IsNullOrWhiteSpace(BoundPropertyName) 
            ? await SuggestionSource(BoundPropertyName, AssociatedObject.Text ?? "").OrderBy(_ => _)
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

            if (AssociatedObject.ItemsSource is IEnumerable<object> _enumerableSource && !_enumerableSource.SyncWithNewSource(_newSource))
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
        AssociatedObject.SelectionChanged -= OnSuggestionChosen;
    }

    //private async void OnTextChanged2(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    //{
    //    var _newItems = await SuggestionSource(BoundPropertyName, sender.Text).ConfigureAwait(false);

    //    await DispatcherQueue.EnqueueAsync(() => AssociatedObject.ItemsSource = _newItems.OrderBy(_ => _)).ConfigureAwait(false);
    //}

    //private void OnSuggestionChosen2(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    //{
    //    //this in addition to EditableItem.NotifyChanges(SelectedProperty) needed so that even 
    //    //if full text written before suggestion choosen still works

    //    sender.Text = args.SelectedItem.ToString();
    //    SelectPropertyCommand.TryExecute(BoundPropertyName);
    //}
}