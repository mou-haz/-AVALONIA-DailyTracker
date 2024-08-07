using System.Runtime.CompilerServices;
using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModel.Abstractions;

namespace DailyTracker.Controls;

public sealed partial class Details : UserControl,INotifyPropertyChanged
{
    private PropertyChangedEventHandler? _propChanged;
    public void OnPropertyChanged(object sender, [CallerMemberName] string? propertyName = null)
    {
        _propChanged?.Invoke(sender, new PropertyChangedEventArgs(propertyName));
    }

    event PropertyChangedEventHandler? INotifyPropertyChanged.PropertyChanged
    {
        add => _propChanged += value;
        remove => _propChanged -= value;
    }

    public Details()
    {
        InitializeComponent();
    }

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
                OnPropertyChanged(this, nameof(ToolbarMode));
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
