namespace DailyTracker.Controls;

public sealed partial class ValidationControl : Grid
{
    public ValidationControl()
    {
        InitializeComponent();
    }

    #region ViewModel
    public BaseModel ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly StyledProperty<BaseModel> ViewModelProperty = AvaloniaProperty.Register<ValidationControl, BaseModel>(nameof(ViewModel));
    
    #endregion
}