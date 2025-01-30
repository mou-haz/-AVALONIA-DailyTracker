using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModels.Abstractions;

namespace DailyTracker.Controls;

public sealed partial class DetailsToolbar : TemplatedControl
{
    #region EntityDetailsToolbarHandler

    public IDetailToolbarHandler EntityDetailsToolbarHandler
    {
        get => GetValue(EntityDetailsToolbarHandlerProperty);
        set => SetValue(EntityDetailsToolbarHandlerProperty, value);
    }

    public static readonly StyledProperty<IDetailToolbarHandler> EntityDetailsToolbarHandlerProperty = AvaloniaProperty
        .Register<DetailsToolbar, IDetailToolbarHandler>(nameof(EntityDetailsToolbarHandler));

    #endregion
}