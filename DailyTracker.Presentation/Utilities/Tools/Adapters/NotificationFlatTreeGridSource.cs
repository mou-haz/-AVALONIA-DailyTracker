using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Notifications.Models.NotificationModels;
using DailyTracker.Base.Domain.Enums.NotificationFrequency;
using DailyTracker.Base.Domain.Enums.NotificationRepeat;
using DailyTracker.Domain.Entities.NotificationEntities;

namespace DailyTracker;

public sealed class
    NotificationFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<NotificationModel, NotificationEntity>
{
    public NotificationFlatTreeGridSource(SourceWithIndexMonitor<NotificationModel, NotificationEntity> items) :
        base(items)
    {
        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<NotificationModel, string>(
                    LocalizationManager.Instance["Title"],
                    model => model.Title,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(300))),
                [nameof(NotificationEntity.Title)]),

            RegisterColumn(
                new TextColumn<NotificationModel, string>(
                    LocalizationManager.Instance["Category"],
                    model => model.Category,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(300))),
                [nameof(NotificationEntity.Category)]),

            RegisterColumn(
                new DatetimeColumn<NotificationModel>(
                    LocalizationManager.Instance["NotificationStartDate"],
                    model => model.NotificationFirstDueDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options:TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(270))),
                [nameof(NotificationEntity.NotificationFirstDueDate)]),

            RegisterColumn(
                new TextColumn<NotificationModel, BaseNotificationFrequency>(
                    LocalizationManager.Instance["NotificationFrequency"],
                    model => model.Frequency,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(150))),
                [nameof(NotificationEntity.Frequency)]),

            RegisterColumn(
                new TextColumn<NotificationModel, double>(
                    LocalizationManager.Instance["NotificationFrequencyDetailed"],
                    model => model.FrequencyByDays,
                    options:TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(150))),
                [nameof(NotificationEntity.FrequencyByDays)]),

            RegisterColumn(
                new TextColumn<NotificationModel, BaseNotificationRepeat>(
                    LocalizationManager.Instance["NotificationRepeat"],
                    model => model.Repeat,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(150))),
                [nameof(NotificationEntity.Repeat)]),

            RegisterColumn(
                new TextColumn<NotificationModel, int>(
                    LocalizationManager.Instance["NotificationRepetitionCount"],
                    model => model.NumberOfRepititions,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(150))),
                [nameof(NotificationEntity.NumberOfRepititions)]),

            RegisterColumn(
                new DatetimeColumn<NotificationModel>(
                    LocalizationManager.Instance["NotificationRepetitionUnitl"],
                    model => model.RepetitionUntil,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: "Not applicable",
                    options:TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(270))),
                [nameof(NotificationEntity.RepetitionUntil)]),

            RegisterColumn(
                new DatetimeColumn<NotificationModel>(
                    LocalizationManager.Instance["NotificationLastDueDate"],
                    model => model.NotificationLastDueDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["NotNotifiyingYet"].ToString(),
                    options:TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(270))),
                [nameof(NotificationEntity.NotificationLastDueDate)]),

            RegisterColumn(
                new TextColumn<NotificationModel, string>(
                    LocalizationManager.Instance["NextDateBasis"],
                    model => model.NextDateBasis.GetDisplayName(),
                    options:TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(75))),
                [nameof(NotificationEntity.NextDateBasis)]),

            RegisterColumn(
                new DatetimeColumn<NotificationModel>(
                    LocalizationManager.Instance["NotificationNextDate"],
                    model => model.NotificationNextDueDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["NoUpcomingNotification"].ToString(),
                    options:TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(270))),
                [nameof(NotificationEntity.NotificationNextDueDate)]),

            RegisterColumn(
                new TextColumn<NotificationModel, string>(
                    LocalizationManager.Instance["Description"],
                    model => model.Description,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(150))),
                [nameof(NotificationEntity.Description)]),

            RegisterColumn(
                new TextColumn<NotificationModel, CompletionState>(
                    LocalizationManager.Instance["CompletionState"],
                    model => model.CompletionState,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(150))),
                [nameof(NotificationEntity.CompletionState)]),

            RegisterColumn(
                new DatetimeColumn<NotificationModel>(
                    LocalizationManager.Instance["NotificationLastDoneDate"],
                    model => model.NotificationLastDoneDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["NotDoneYey"].ToString(),
                    options:TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(270))),
                [nameof(NotificationEntity.NotificationLastDoneDate)]),

            RegisterColumn(
                new DatetimeColumn<NotificationModel>(
                    LocalizationManager.Instance["LastModified"],
                    model => model.LastModified.Value,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NotificationModel>(new GridLength(270))),
                [nameof(NotificationEntity.LastModified)]),
        ]);
    }
}