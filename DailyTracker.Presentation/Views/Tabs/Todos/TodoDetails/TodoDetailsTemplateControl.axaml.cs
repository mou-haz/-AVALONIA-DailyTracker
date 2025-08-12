using DailyTracker.MVVM.Todos.Models.CheckpointModels;
using DailyTracker.MVVM.Todos.ViewModels.Details;

namespace DailyTracker.Views;

public sealed partial class TodoDetailsTemplateControl : BaseCustomDetails
{
    public TodoDetailsTemplateControl()
    {
        InitializeComponent();

        detailsGrid.AddWeakSelectionChangedListener(treeDataGrid =>
        {
            deleteButton.CommandParameter = treeDataGrid.RowSelection?.SelectedItems?.AsList();
        });
    }

    protected override void UpdateToMiniLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

        Grid.SetRowSpan(informationPanel, 1);

        Grid.SetColumn(datesAndCheckpointsPanel, 0);
        Grid.SetRow(datesAndCheckpointsPanel, 2);
        Grid.SetRowSpan(datesAndCheckpointsPanel, 1);

        detailsGrid.MaxHeight = 300;
    }

    protected override void UpdateToNormalLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

        Grid.SetRowSpan(informationPanel, 3);

        Grid.SetColumn(datesAndCheckpointsPanel, 2);
        Grid.SetRow(datesAndCheckpointsPanel, 0);
        Grid.SetRowSpan(datesAndCheckpointsPanel, 3);
      
        detailsGrid.MaxHeight = double.PositiveInfinity;
    }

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
                nameof(CheckpointModel.CheckpointStartdate),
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
                    nameof(CheckpointModel.CheckpointDonedate),
                    width: GridLength.Star),
            ]);

            ITreeDataGridSource _tdgs = result;
            _tdgs.SortBy(startdateColumn, ListSortDirection.Descending);
            return result;
        });
}