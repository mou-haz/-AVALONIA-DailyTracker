using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModel.Abstractions;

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

    // private void OnEntityDetailToolbarHandlerChanged()
    // {
    //     DetailsViewModel.PropertyChanged += (sender, args) =>
    //     {
    //         if (ToolbarModeDependantOnProperty(args.PropertyName))
    //         {
    //             RaisePropertyChanged(ToolbarModeProperty, null, ToolbarMode);
    //         }
    //     };
    // }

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