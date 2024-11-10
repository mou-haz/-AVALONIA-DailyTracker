using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModel.Abstractions;

namespace DailyTracker.Controls;

public sealed partial class DetailsToolbar : TemplatedControl, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UpdateControl();
    }

    #region EntityDetailsToolbarHandler
    public IDetailToolbarHandler EntityDetailsToolbarHandler
    {
        get => GetValue(EntityDetailsToolbarHandlerProperty);
        set => SetValue(EntityDetailsToolbarHandlerProperty, value);
    }

    public static readonly StyledProperty<IDetailToolbarHandler> EntityDetailsToolbarHandlerProperty = AvaloniaProperty
        .Register<DetailsToolbar,IDetailToolbarHandler>(nameof(EntityDetailsToolbarHandler));
    #endregion

    #region ToolbarMode
    public DetailToolbarMode ToolbarMode
    {
        get => GetValue(ToolbarModeProperty);
        set => SetValue(ToolbarModeProperty, value);
    }

    private void ToolbarModeChanged()
    {
        UpdateControl();
    }

    public static readonly StyledProperty<DetailToolbarMode> ToolbarModeProperty = AvaloniaProperty
        .Register<DetailsToolbar,DetailToolbarMode>(nameof(ToolbarMode));
    #endregion

    public bool IsAddButtonEnabled => ToolbarMode == DetailToolbarMode.Add;
    public bool IsEditButtonEnabled => ToolbarMode == DetailToolbarMode.AddEditdDelete;
    public bool IsDeleteButtonEnabled => ToolbarMode == DetailToolbarMode.AddEditdDelete;
    public bool IsCancelButtonEnabled => ToolbarMode == DetailToolbarMode.AddEditdDelete || ToolbarMode == DetailToolbarMode.CancelSave;
    public bool IsSaveButtonEnabled => ToolbarMode == DetailToolbarMode.CancelSave;

    private void UpdateControl()
    {
        NotifyPropertyChanged(nameof(IsAddButtonEnabled));
        NotifyPropertyChanged(nameof(IsEditButtonEnabled));
        NotifyPropertyChanged(nameof(IsDeleteButtonEnabled));
        NotifyPropertyChanged(nameof(IsCancelButtonEnabled));
        NotifyPropertyChanged(nameof(IsSaveButtonEnabled));
    }

    private void NotifyPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ToolbarModeProperty)
        {
            ToolbarModeChanged();
        }
        
        base.OnPropertyChanged(change);
    }
}