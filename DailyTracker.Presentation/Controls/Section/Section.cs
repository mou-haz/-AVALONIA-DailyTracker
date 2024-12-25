using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Base.Application.Utilities.Operation;

namespace DailyTracker.Controls;

public sealed class Section : ContentControl
{
    #region HeaderButtonCommand
    public IRelayCommand HeaderButtonCommand
    {
        get => GetValue(HeaderButtonCommandProperty);
        set => SetValue(HeaderButtonCommandProperty, value);
    }

    public static readonly StyledProperty<IRelayCommand> HeaderButtonCommandProperty =
        AvaloniaProperty.Register<Section, IRelayCommand>(nameof(HeaderButtonCommand));
    #endregion

    #region Header

    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly StyledProperty<object> HeaderProperty =
        AvaloniaProperty.Register<Section, object>(nameof(Header));

    #endregion

    #region HeaderTemplate

    public DataTemplate HeaderTemplate
    {
        get => GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    public static readonly StyledProperty<DataTemplate> HeaderTemplateProperty =
        AvaloniaProperty.Register<Section, DataTemplate>(nameof(HeaderTemplate));

    #endregion

    #region HeaderButtonGlyph

    public string HeaderButtonGlyph
    {
        get => GetValue(HeaderButtonGlyphProperty);
        set => SetValue(HeaderButtonGlyphProperty, value);
    }

    public static readonly StyledProperty<string> HeaderButtonGlyphProperty =
        AvaloniaProperty.Register<Section, string>(nameof(HeaderButtonGlyph));

    #endregion

    #region LoadingItem

    public LoadingItem LoadingItem
    {
        get => (LoadingItem)GetValue(LoadingItemProperty);
        set => SetValue(LoadingItemProperty, value);
    }

    public static readonly StyledProperty<object> LoadingItemProperty =
        AvaloniaProperty.Register<Section, object>(nameof(LoadingItem));

    #endregion

    #region IsBusy

    public bool IsBusy
    {
        get => GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    public static readonly StyledProperty<bool> IsBusyProperty =
        AvaloniaProperty.Register<Section, bool>(nameof(IsBusy));

    #endregion

    #region HeaderButtonLabel

    public string HeaderButtonLabel
    {
        get => GetValue(HeaderButtonLabelProperty);
        set => SetValue(HeaderButtonLabelProperty, value);
    }

    public static readonly StyledProperty<string> HeaderButtonLabelProperty =
        AvaloniaProperty.Register<Section, string>(nameof(HeaderButtonLabel), string.Empty);

    #endregion

    #region IsButtonVisible

    public bool IsButtonVisible
    {
        get => GetValue(IsButtonVisibleProperty);
        set => SetValue(IsButtonVisibleProperty, value);
    }

    public static readonly StyledProperty<bool> IsButtonVisibleProperty =
        AvaloniaProperty.Register<Section, bool>(nameof(IsButtonVisible));

    #endregion

    #region Footer

    public object Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    public static readonly StyledProperty<object> FooterProperty =
        AvaloniaProperty.Register<Section, object>(nameof(Footer));

    #endregion

    #region FooterTemplate

    public DataTemplate FooterTemplate
    {
        get => GetValue(FooterTemplateProperty);
        set => SetValue(FooterTemplateProperty, value);
    }

    public static readonly StyledProperty<DataTemplate> FooterTemplateProperty =
        AvaloniaProperty.Register<Section, DataTemplate>(nameof(FooterTemplate));

    #endregion
}