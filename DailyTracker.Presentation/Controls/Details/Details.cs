using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModels.Abstractions;

namespace DailyTracker.Controls;

public sealed partial class Details : TemplatedControl
{
    #region DetailsViewModel

    public BaseEntityDetailsViewModel DetailsViewModel
    {
        get => GetValue(DetailsViewModelProperty);
        set => SetValue(DetailsViewModelProperty, value);
    }

    public static readonly StyledProperty<BaseEntityDetailsViewModel> DetailsViewModelProperty = AvaloniaProperty
        .Register<Details, BaseEntityDetailsViewModel>(nameof(DetailsViewModel));

    #endregion

    #region DetailsTemplate

    public DataTemplate DetailsTemplate
    {
        get => GetValue(DetailsTemplateProperty);
        set => SetValue(DetailsTemplateProperty, value);
    }

    public static readonly StyledProperty<DataTemplate> DetailsTemplateProperty = AvaloniaProperty
        .Register<Details, DataTemplate>(nameof(DetailsTemplate));

    #endregion
}