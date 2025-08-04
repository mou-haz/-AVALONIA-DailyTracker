using DailyTracker.Base.Application.Extensions.Commands;

namespace DailyTracker.Styles;

public sealed class AutoSuggestBoxIsTextFromSuggestionsBehavior : Behavior<AutoCompleteBox>
{
    #region SetIsTextFromSuggestionCommand

    public IRelayCommand<bool> SetIsTextFromSuggestionCommand
    {
        get => GetValue(SetIsTextFromSuggestionCommandProperty);
        set => SetValue(SetIsTextFromSuggestionCommandProperty, value);
    }

    public static readonly StyledProperty<IRelayCommand<bool>> SetIsTextFromSuggestionCommandProperty =
        AvaloniaProperty.Register<AutoSuggestBoxIsTextFromSuggestionsBehavior, IRelayCommand<bool>>(
            nameof(SetIsTextFromSuggestionCommand));

    #endregion

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.TextChanged += OnTextChanged;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.TextChanged -= OnTextChanged;
    }

    private void OnTextChanged(object sender, TextChangedEventArgs args)
    {
        SetIsTextFromSuggestionCommand.TryExecute(AssociatedObject?.ItemsSource is IList source &&
                                                  source.Contains(AssociatedObject.Text));
    }
}