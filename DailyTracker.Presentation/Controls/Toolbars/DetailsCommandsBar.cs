using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModels.Abstractions;

namespace DailyTracker.Controls;

public sealed class DetailsCommandsBar : TemplatedControl
{
    #region EntityDetailsToolbarHandler

    public IDetailToolbarHandler EntityDetailsToolbarHandler
    {
        get => GetValue(EntityDetailsToolbarHandlerProperty);
        set => SetValue(EntityDetailsToolbarHandlerProperty, value);
    }

    public static readonly StyledProperty<IDetailToolbarHandler> EntityDetailsToolbarHandlerProperty = AvaloniaProperty
        .Register<DetailsCommandsBar, IDetailToolbarHandler>(nameof(EntityDetailsToolbarHandler));

    #endregion
}