using DailyTracker.Application.Todos.Models.CheckpointModels;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.TodoEntities;

namespace DailyTracker.Views;

public sealed partial class TodoView : DetailsPageWithAuxillarySupport<TodoModel, TodoEntity>
{
    public TodoView()
    {
        InitializeComponent();
    }

    #region CanEdit

    public static readonly StyledProperty<bool> CanEditProperty =
        AvaloniaProperty.Register<TodoView, bool>(nameof(CanEdit), true);

    public bool CanEdit
    {
        get => GetValue(CanEditProperty);
        set => SetValue(CanEditProperty, value);
    }

    #endregion

    private static FuncMultiValueConverter<object, FlatTreeDataGridSource<CheckpointModel>>?
        _observableCheckpointsToTreeListConverter;

    public static FuncMultiValueConverter<object, FlatTreeDataGridSource<CheckpointModel>>
        ObservableCheckpointsToTreeListConverter => _observableCheckpointsToTreeListConverter ??=
        new(parameters =>
        {
            var parametersArray = parameters.AsArray();
            if (parametersArray.Length < 2 || parametersArray[0] is not TodoDetailsViewModel viewModel ||
                parametersArray[1] is not IEnumerable<CheckpointModel> source)
            {
                return null;
            }

            var result = new FlatTreeDataGridSource<CheckpointModel>(source);
            var startdateColumn = new DatetimeColumn<CheckpointModel>(
                LocalizationManager.Instance["CheckpointsStartdate"],
                model => model.CheckpointStartdate,
                (model, newValue) => model.CheckpointStartdate = newValue,
                width: GridLength.Star);

            result.Columns.AddRange(
            [
                new IndicatorColumn<CheckpointModel>(model => model),

                new AutoCompleteColumn<CheckpointModel>(
                    LocalizationManager.Instance["Checkpoint"],
                    model => model.Name,
                    boundPropertyName: nameof(CheckpointModel.Name),
                    suggestionSource: viewModel.SuggestionSource,
                    (model, newName) => model.Name = newName,
                    width: GridLength.Star),

                startdateColumn,

                new DatetimeColumn<CheckpointModel>(
                    LocalizationManager.Instance["CheckpointEnddate"],
                    model => model.CheckpointDonedate,
                    (model, newValue) => model.CheckpointDonedate = newValue,
                    width: GridLength.Star),
            ]);

            ITreeDataGridSource _tdgs = result;
            _tdgs.SortBy(startdateColumn, ListSortDirection.Descending);
            return result;
        });
}