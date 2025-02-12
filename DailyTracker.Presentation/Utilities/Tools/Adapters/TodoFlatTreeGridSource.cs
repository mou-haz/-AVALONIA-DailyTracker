using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Domain.Entities.TodoEntities;

namespace DailyTracker;

public sealed class TodoFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<TodoModel, TodoEntity>
{
    public TodoFlatTreeGridSource(SourceWithIndexMonitor<TodoModel, TodoEntity> items) : base(items)
    {
        var doneDateColumn =
            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    Base.Domain.Localization.Resources.DoneDate,
                    model => model.DoneDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["NotDoneYet"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new GridLength(270))),
                [nameof(TodoModel.DoneDate)]);
        
        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Duefrom"],
                    model => model.Duefrom,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(300))),
                [nameof(TodoEntity.Duefrom)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Dueto"],
                    model => model.Dueto,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(300))),
                [nameof(TodoEntity.Dueto)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Category"],
                    model => model.Category,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(150))),
                [nameof(TodoEntity.Category)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Todo"],
                    model => model.Todo,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(150))),
                [nameof(TodoEntity.Todo)]),

            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    LocalizationManager.Instance["Startdate"],
                    model => model.StartDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(270))),
                [nameof(TodoEntity.StartDate)]),

            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    LocalizationManager.Instance["Duedate"],
                    model => model.DueDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(270))),
                [nameof(TodoEntity.DueDate)]),

            doneDateColumn,

            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    LocalizationManager.Instance["AddedDate"],
                    model => model.AddedDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(270))),
                [nameof(TodoEntity.AddedDate)]),

            RegisterColumn(
                new DatetimeColumn<TodoModel>(
                    LocalizationManager.Instance["LastModified"],
                    model => model.LastModified!.Value,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(270))),
                [nameof(TodoEntity.LastModified)]),

            RegisterColumn(
                new TextColumn<TodoModel, string>(
                    LocalizationManager.Instance["Duration"],
                    model => TimeConverterService.Default.GetStringFromTimeSpan(TimeSpan.FromMinutes(model.Duration)),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<TodoModel>(new(150))),
                [nameof(TodoEntity.Duration)]),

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
                [nameof(TodoEntity.CheckpointsSummary)]),
        ]);
        
        ITreeDataGridSource tdgs = this;
        tdgs.SortBy(doneDateColumn, ListSortDirection.Descending);
    }
}