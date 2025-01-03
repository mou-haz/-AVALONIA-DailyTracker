namespace DailyTracker.Controls;

public partial class CustomTimePickerPresenter : TimePickerPresenter
{
    protected override Type StyleKeyOverride { get; } = typeof(TimePickerPresenter);
    
    [RelayCommand]
    private void OnCallConfirmed() => OnConfirmed();
}