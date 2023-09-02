using Avalonia.Controls.Primitives;

namespace DailyTracker.Controls;

public sealed partial class ValidationControl : TemplatedControl
{

    #region ViewModel
    public BaseModel ViewModel
    {
        get => (BaseModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly StyledProperty<BaseModel> ViewModelProperty = AvaloniaProperty.Register<ValidationControl, BaseModel>(nameof(ViewModel));
    #endregion

    #region ShowErrorsCommand
    public ICommand ShowErrorsCommand
    {
        get => GetValue(ShowErrorsCommandProperty);
        set => SetValue(ShowErrorsCommandProperty, value);
    }
    public static readonly StyledProperty<ICommand> ShowErrorsCommandProperty = AvaloniaProperty.Register<ValidationControl, ICommand>(nameof(ShowErrorsCommand));

    #endregion
}