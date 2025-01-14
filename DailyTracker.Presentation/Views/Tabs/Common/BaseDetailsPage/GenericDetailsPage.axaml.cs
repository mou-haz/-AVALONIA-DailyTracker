using Avalonia.Controls.Templates;

namespace DailyTracker.Views;

public partial class GenericDetailsPage : UserControl
{
    public GenericDetailsPage()
    {
        InitializeComponent();
    }

    public IDataTemplate DetailsTemplate
    {
        get => GetValue(DetailsTemplateProperty);
        set => SetValue(DetailsTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> DetailsTemplateProperty =
        AvaloniaProperty.Register<GenericDetailsPage, IDataTemplate>(nameof(DetailsTemplate));
}