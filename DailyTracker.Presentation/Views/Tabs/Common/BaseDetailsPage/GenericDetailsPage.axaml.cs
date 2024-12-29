using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml;
using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModel;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Base.Application.DerivedModels.ViewWrapper;
using DailyTracker.Base.Domain.Entities.BaseAuditableEntity;
using DailyTracker.Base.Domain.Entities.BaseEntity;
using DailyTracker.Domain.Entities.TodoEntities;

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