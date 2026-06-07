using DailyTracker.MVVM.Notes.Models;
using DailyTracker.SharedUI;
using DailyTracker.SharedUI.ViewHelpers;

namespace DailyTracker.Views;

public sealed partial class NotepointsContainer() : GenericSubItemsContainer<NotepointModel>([
    new DefaultSortingOption<NotepointModel, NotepointSortingOptions>(p => p.Description, new DescriptionsLocalizationSource(),
        NotepointSortingOptions.Description),
    new DefaultSortingOption<NotepointModel, NotepointSortingOptions>(p => p.Datetime,
        new DatetimeLocalizationSource(),
        NotepointSortingOptions.Date),
    new DefaultSortingOption<NotepointModel, NotepointSortingOptions>(p => p.Value,
        new ValueLocalizationSource(),
        NotepointSortingOptions.Value)
]);