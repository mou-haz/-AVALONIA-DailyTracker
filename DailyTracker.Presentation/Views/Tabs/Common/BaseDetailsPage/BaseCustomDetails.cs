using DailyTracker.Base.Application.Suggestions;

namespace DailyTracker.Views;

public class BaseCustomDetails : UserControl
{
    #region CanEdit

    public static readonly StyledProperty<bool> CanEditProperty =
        AvaloniaProperty.Register<BaseCustomDetails, bool>(nameof(CanEdit), true);

    public bool CanEdit
    {
        get => GetValue(CanEditProperty);
        set => SetValue(CanEditProperty, value);
    }

    #endregion

    #region SuggestionsSource

    public static readonly StyledProperty<IEntitySuggestionsHelper> SuggestionsSourceProperty =
        AvaloniaProperty.Register<BaseCustomDetails, IEntitySuggestionsHelper>(nameof(SuggestionsSource));

    public IEntitySuggestionsHelper SuggestionsSource
    {
        get => GetValue(SuggestionsSourceProperty);
        set => SetValue(SuggestionsSourceProperty, value);
    }

    #endregion

    #region ShowAuxillaryCommand

    public static readonly StyledProperty<ICommand> ShowAuxillaryCommandProperty =
        AvaloniaProperty.Register<BaseCustomDetails, ICommand>(nameof(ShowAuxillaryCommand), null);

    public ICommand ShowAuxillaryCommand
    {
        get => GetValue(ShowAuxillaryCommandProperty);
        set => SetValue(ShowAuxillaryCommandProperty, value);
    }

    #endregion

    #region IsMini
    public bool IsMini
    {
        get => GetValue(IsMiniProperty);
        set => SetValue(IsMiniProperty, value);
    }

    public static readonly StyledProperty<bool> IsMiniProperty = AvaloniaProperty.Register<BaseCustomDetails, bool>(
        nameof(IsMini));
    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property.Name is nameof(IsMini))
        {
            HadleIsMiniChanges();
        }
        
        base.OnPropertyChanged(change);
    }

    private void HadleIsMiniChanges()
    {
        if (IsMini)
        {
            UpdateToMiniLayout();
        }
        else
        {
            UpdateToNormalLayout();
        }
    }

    protected virtual void UpdateToMiniLayout()
    {
    }

    protected virtual void UpdateToNormalLayout()
    {
    }
}