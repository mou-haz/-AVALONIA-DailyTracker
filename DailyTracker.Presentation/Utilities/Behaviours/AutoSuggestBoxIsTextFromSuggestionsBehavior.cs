using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Styles;

public sealed class AutoSuggestBoxIsTextFromSuggestionsBehavior : Behavior<AutoSuggestBox>
{
    #region SetIsTextFromSuggestionCommand
    public IRelayCommand<bool> SetIsTextFromSuggestionCommand
    {
        get => (IRelayCommand<bool>)GetValue(SetIsTextFromSuggestionCommandProperty);
        set => SetValue(SetIsTextFromSuggestionCommandProperty, value);
    }

    public static readonly DependencyProperty SetIsTextFromSuggestionCommandProperty = DependencyProperty.Register(nameof(SetIsTextFromSuggestionCommand), typeof(IRelayCommand<bool>), typeof(AutoSuggestBoxIsTextFromSuggestionsConverter), new PropertyMetadata(null));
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

    private void OnTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        SetIsTextFromSuggestionCommand.TryExecute(sender.ItemsSource is IList source && source.Contains(sender.Text));
    }
}