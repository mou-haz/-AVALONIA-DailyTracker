using DailyTracker.Base.Application.BaseModels.BaseModel;
using DailyTracker.Base.Domain.Entities.BaseEntity;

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

    public static readonly StyledProperty<BaseModel> ViewModelProperty =
        AvaloniaProperty.Register<ValidationControl, BaseModel>(nameof(ViewModel));

    #endregion

    public static FuncValueConverter<ModelValidationResult, bool> SuccessConverter { get; } =
        new FuncValueConverter<ModelValidationResult, bool>(result => result is ModelValidationResult.Valid);

    public static FuncValueConverter<ModelValidationResult, bool> FailConverter { get; } =
        new FuncValueConverter<ModelValidationResult, bool>(result => result is ModelValidationResult.NotValid);
}