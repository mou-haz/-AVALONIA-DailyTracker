using Avalonia.Controls.Templates;

namespace DailyTracker.Views;

public partial class BaseGridListPage : UserControl
{
    public BaseGridListPage()
    {
        InitializeComponent();
    }

    #region ItemCornerRadius

    public CornerRadius ItemCornerRadius
    {
        get => GetValue(ItemCornerRadiusProperty);
        set => SetValue(ItemCornerRadiusProperty, value);
    }

    public static readonly StyledProperty<CornerRadius> ItemCornerRadiusProperty =
        AvaloniaProperty.Register<BaseGridListPage, CornerRadius>(nameof(ItemCornerRadius),
            new CornerRadius(9));

    #endregion

    #region ItemTemplate
    public IDataTemplate ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> ItemTemplateProperty =
        AvaloniaProperty.Register<BaseGridListPage, IDataTemplate>(nameof(ItemTemplate));
    #endregion

    #region CountLabel

    public string CountLabel
    {
        get => GetValue(CountLabelProperty);
        set => SetValue(CountLabelProperty, value);
    }

    public static readonly StyledProperty<string> CountLabelProperty =
        AvaloniaProperty.Register<BaseGridListPage, string>(
            nameof(CountLabel),
            string.Empty);

    #endregion

    #region HeaderFoot

    public object HeaderFoot
    {
        get => GetValue(HeaderFootProperty);
        set => SetValue(HeaderFootProperty, value);
    }

    public static readonly StyledProperty<object> HeaderFootProperty =
        AvaloniaProperty.Register<BaseGridListPage, object>(
            nameof(HeaderFoot));

    #endregion

    #region Summaries

    //TODO: don't use default value here, as it seems to be used for all controls ?!
    public CustomUIElementCollection Summaries
    {
        get => GetValue(SummariesProperty);
        set => SetValue(SummariesProperty, value);
    }

    public static readonly StyledProperty<CustomUIElementCollection> SummariesProperty =
        AvaloniaProperty.Register<BaseGridListPage, CustomUIElementCollection>(
            nameof(Summaries));

    #endregion

}