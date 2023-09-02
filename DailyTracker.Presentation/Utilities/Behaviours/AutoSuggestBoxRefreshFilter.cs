using Avalonia.Threading;

namespace DailyTracker.Styles;

public sealed class AutoSuggestBoxWithSelectionCommandSuggestionSource: Behavior<AutoCompleteBox>
{
    #region BoundPropertyName
    public string BoundPropertyName
    {
        get => (string)GetValue(BoundPropertyNameProperty);
        set => SetValue(BoundPropertyNameProperty, value);
    }

    public static readonly AvaloniaProperty BoundPropertyNameProperty = AvaloniaProperty.Register<AutoSuggestBoxWithSelectionCommandSuggestionSource,string>(nameof(BoundPropertyName), defaultValue: null);
    #endregion

    #region SelectPropertyCommand
    public ICommand SelectPropertyCommand
    {
        get => (ICommand)GetValue(SelectPropertyCommandProperty);
        set => SetValue(SelectPropertyCommandProperty, value);
    }

    public static readonly AvaloniaProperty SelectPropertyCommandProperty = AvaloniaProperty.Register<AutoSuggestBoxWithSelectionCommandSuggestionSource, ICommand>(nameof(SelectPropertyCommand));
    #endregion

    #region SuggestionSource
    public Func<string,string,Task<IEnumerable< string>>> SuggestionSource
    {
        get => (Func<string,string,Task<IEnumerable< string>>>)GetValue(SuggestionSourceProperty);
        set => SetValue(SuggestionSourceProperty, value);
    }

    public static readonly AvaloniaProperty SuggestionSourceProperty = AvaloniaProperty.Register<AutoSuggestBoxWithSelectionCommandSuggestionSource, Func<string, string, Task<IEnumerable<string>>>>(nameof(SuggestionSource));
    #endregion

    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.TextChanged += OnTextChanged;
        AssociatedObject.SelectionChanged += OnSuggestionChosen;
    }

    private void OnSuggestionChosen(object? sender, SelectionChangedEventArgs e)
    {
        //this in addition to EditableItem.NotifyChanges(SelectedProperty) needed so that even 
        //if full text written before suggestion choosen still works

        //AssociatedObject.Text = e.AddedItems.OfType<object>().FirstOrDefault();
        SelectPropertyCommand.TryExecute(BoundPropertyName);
    }

    private async void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        var _newItems = await SuggestionSource(BoundPropertyName, AssociatedObject.Text).ConfigureAwait(false);

        await Dispatcher.UIThread.InvokeAsync(() => AssociatedObject.ItemsSource = _newItems.OrderBy(_ => _));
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