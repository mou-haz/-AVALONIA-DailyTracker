using DailyTracker.Styles;

namespace DailyTracker.Behaviours;

public class HighlightTextBehavior : Behavior<TextBlock>
{
    private TextBlockHighlightHelper _highlightHelper;
    private IDisposable _highlightObserve;

    protected override void OnAttached()
    {
        base.OnAttached();
        _highlightHelper = new(AssociatedObject);
        _highlightObserve = this.GetPropertyChangedObservable(HighlightTextProperty).Subscribe(OnHighlightTextChanged);
    }

    private void OnHighlightTextChanged(AvaloniaPropertyChangedEventArgs arg)
    {
        _highlightHelper.HighlightingText = (string)arg.NewValue;
    }

    protected override void OnDetaching()
    {
        _highlightObserve.Dispose();
        _highlightHelper = null;
        base.OnDetaching();
    }
    
    #region HighlightText
    public static readonly StyledProperty<string> HighlightTextProperty =
        AvaloniaProperty.Register<HighlightTextBehavior, string>(nameof(HighlightText));
    
    public string HighlightText
    {
        get => GetValue(HighlightTextProperty);
        set => SetValue(HighlightTextProperty, value);
    }
    #endregion
}