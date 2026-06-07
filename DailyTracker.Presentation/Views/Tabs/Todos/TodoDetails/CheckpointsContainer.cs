using DailyTracker.MVVM.Todos.Models.Checkpoints;
using DailyTracker.SharedUI;
using DailyTracker.SharedUI.ViewHelpers;

namespace DailyTracker.Views;

public sealed partial class CheckpointsContainer() : GenericSubItemsContainer<CheckpointModel>(
[
    new DefaultSortingOption<CheckpointModel, CheckpointSortingOptions>(p => p.Name, new NameLocalizationSource(),
        CheckpointSortingOptions.Name),
    new DefaultSortingOption<CheckpointModel, CheckpointSortingOptions>(p => p.CheckpointStartdate,
        new StartdateLocalizationSource(),
        CheckpointSortingOptions.StartDate),
    new DefaultSortingOption<CheckpointModel, CheckpointSortingOptions>(p => p.CheckpointDonedate,
        new DonedateLocalizationSource(),
        CheckpointSortingOptions.DoneDate)
]);