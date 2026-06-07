using DailyTracker.Domain.Entities.Todos;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Todos.Models.Todos;

namespace DailyTracker;

public sealed class TodoFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<TodoModel, TodoEntity>
{
    public TodoFlatTreeGridSource(SourceWithIndexMonitor<TodoModel, TodoEntity> items) : base(items)
    {
        var oneGridLength = new GridLength(1);
        
        var doneDateColumn =
            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    Base.Domain.Localization.Resources.DoneDate,
                    model => model.DoneDate,
                    width: new GridLength(1.5, GridUnitType.Star),
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["NotDoneYet"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(oneGridLength)),
                [nameof(TodoModel.DoneDate)]);

        Columns.AddRange(
        [
            // RegisterColumn(
            //     new TextColumn<TodoModel, string>(
            //         LocalizationManager.Instance["Duefrom"],
            //         model => model.Duefrom,
            //         options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(300))),
            //     [nameof(TodoEntity.Duefrom)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Dueto"],
                    model => model.Dueto,
                    width: new GridLength(2, GridUnitType.Star),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(oneGridLength)),
                [nameof(TodoEntity.Dueto)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Category"],
                    model => model.Category,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(oneGridLength)),
                [nameof(TodoEntity.Category)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Todo"],
                    model => model.Todo,
                    width: new GridLength(2, GridUnitType.Star),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(oneGridLength)),
                [nameof(TodoEntity.Todo)]),

            // RegisterColumn(
            //     new DatetimeColumn<TodoModel>(
            //         LocalizationManager.Instance["Startdate"],
            //         model => model.StartDate,
            //         displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
            //         options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(270))),
            //     [nameof(TodoEntity.StartDate)]),

            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    LocalizationManager.Instance["Duedate"],
                    model => model.DueDate,
                    width: new GridLength(1.5, GridUnitType.Star),
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(oneGridLength)),
                [nameof(TodoEntity.DueDate)]),

            doneDateColumn,

            // RegisterColumn(
            //     new DatetimeColumn<TodoModel>(
            //         LocalizationManager.Instance["AddedDate"],
            //         model => model.AddedDate,
            //         displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
            //         options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new GridLength(1.5, GridUnitType.Star))),
            //     [nameof(TodoEntity.AddedDate)]),

            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    LocalizationManager.Instance["LastModified"],
                    model => model.LastModified!.Value,
                    width: GridLength.Star,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(oneGridLength)),
                [nameof(TodoEntity.LastModified)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Duration"],
                    model => TimeConverterService.Instance.GetStringFromTimeSpan(TimeSpan.FromMinutes(model.Duration)),
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(oneGridLength)),
                [nameof(TodoEntity.Duration)]),

            /*
            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Notes"],
                    model => model.Notes,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(350))),
                [nameof(TodoEntity.Notes)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Checkpoints"],
                    model => model.CheckpointsSummary,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(350))),
                [nameof(TodoEntity.CheckpointsSummary)])*/
        ]);

        ITreeDataGridSource tdgs = this;
        tdgs.SortBy(doneDateColumn, ListSortDirection.Descending);
    }
}