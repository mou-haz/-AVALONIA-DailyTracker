namespace DailyTracker.Controls;

public sealed class AdaptiveContentControl : TemplatedControl
{
    private Border? _inlineHost;
    private Border? _popupContent;
    private Popup? _popupHost;
    private Control? _contentSnapshot;

    static AdaptiveContentControl()
    {
        IsActiveProperty.Changed.Subscribe(OnStateChanged);
        InlineModeProperty.Changed.Subscribe(OnStateChanged);
        ContentProperty.Changed.Subscribe(OnContentChanged);
    }

    private static void OnStateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Sender is AdaptiveContentControl c)
        {
            c.UpdateMode();
        }
    }

    private static void OnContentChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Sender is AdaptiveContentControl c)
        {
            c.AttachContent();
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _inlineHost = e.NameScope.Find<Border>("PART_InlineHost");
        _popupContent = e.NameScope.Find<Border>("PART_PopupContent");
        _popupHost = e.NameScope.Find<Popup>("PART_PopupHost");

        _popupHost.Closed += OnPopupClosed;
        
        UpdateMode();
        AttachContent();
    }

    private void OnPopupClosed(object? sender, EventArgs e)
    {
        if (!InlineMode)
        {
            IsActive = false;
        }
    }

    private void AttachContent()
    {
        if (Content is null)
            return;

        _contentSnapshot = Content;

        if (_inlineHost != null && InlineMode)
        {
            _popupContent?.Child = null;
            _inlineHost.Child = _contentSnapshot;
        }

        if (_popupContent != null && !InlineMode)
        {
            _inlineHost?.Child = null;
            _popupContent.Child = _contentSnapshot;
        }
    }

    private void UpdateMode()
    {
        if (_popupContent is null || _inlineHost is null || _popupHost is null)
            return;

        if (InlineMode)
        {
            _popupContent.Child = null;

            _inlineHost.IsVisible = IsActive;
            _inlineHost.Child = _contentSnapshot;
        }
        else
        {
            _inlineHost.Child = null;

            _popupHost.IsOpen = IsActive;
            _popupContent.Child = _contentSnapshot;
        }
    }

    public Control? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    public static readonly StyledProperty<Control?> ContentProperty =
        AvaloniaProperty.Register<AdaptiveContentControl, Control?>(nameof(Content));

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<AdaptiveContentControl, bool>(nameof(IsActive));

    public bool InlineMode
    {
        get => GetValue(InlineModeProperty);
        set => SetValue(InlineModeProperty, value);
    }

    public static readonly StyledProperty<bool> InlineModeProperty =
        AvaloniaProperty.Register<AdaptiveContentControl, bool>(nameof(InlineMode));
}