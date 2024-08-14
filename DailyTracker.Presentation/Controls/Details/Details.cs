using System.Runtime.CompilerServices;
using Avalonia.Controls.Primitives;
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
        .Register<Details,BaseEntityDetailsViewModel>(nameof(DetailsViewModel));
    private void OnEntityDetailToolbarHandlerChanged()
    {
        DetailsViewModel.PropertyChanged += (sender, args) =>
        {
            if (ToolbarModeDependantOnProperty(args.PropertyName))
            {
                RaisePropertyChanged(ToolbarModeProperty, null, ToolbarMode);
            }
        };
    }
    #endregion

    #region DetailsTemplate
    public DataTemplate DetailsTemplate
    {
        get => GetValue(DetailsTemplateProperty);
        set => SetValue(DetailsTemplateProperty, value);
    }

    public static readonly StyledProperty<DataTemplate> DetailsTemplateProperty = AvaloniaProperty
        .Register<Details,DataTemplate>(nameof(DetailsTemplate));
    #endregion

    public static readonly DirectProperty<Details, DetailToolbarMode?> ToolbarModeProperty =
        AvaloniaProperty.RegisterDirect<Details, DetailToolbarMode?>(nameof(ToolbarMode),
            owner => owner.ToolbarMode);
    
    public DetailToolbarMode ToolbarMode
    {
        get
        {
            if (DetailsViewModel?.IsEditMode == true)
            {
                return DetailToolbarMode.CancelSave;
            }

            return DetailsViewModel?.IsItemSelected == true 
                ? DetailToolbarMode.AddEditdDelete 
                : DetailToolbarMode.Add;
        }
    }

    private static bool ToolbarModeDependantOnProperty(string propertyName) =>
        propertyName is nameof(IDetailToolbarHandler.IsEditMode) or nameof(IDetailToolbarHandler.IsItemSelected);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == DetailsViewModelProperty)
        {
            OnEntityDetailToolbarHandlerChanged();
        }
        else
        {
            base.OnPropertyChanged(change);
        }
    }
}
