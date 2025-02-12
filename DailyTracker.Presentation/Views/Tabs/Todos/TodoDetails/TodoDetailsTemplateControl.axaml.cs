using DailyTracker.Application.Todos.Models.CheckpointModels;
using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoDetailsTemplateControl : UserControl
{
    public TodoDetailsTemplateControl()
    {
        InitializeComponent();

        detailsGrid.AddWeakSelectionChangedListener(treeDataGrid =>
        {
            deleteButton.CommandParameter = treeDataGrid.RowSelection?.SelectedItems?.AsList();
        });
    }

    #region IsMini
    public bool IsMini
    {
        get => GetValue(IsMiniProperty);
        set => SetValue(IsMiniProperty, value);
    }

    public static readonly StyledProperty<bool> IsMiniProperty = AvaloniaProperty.Register<TodoDetailsTemplateControl, bool>(
        nameof(IsMini));
    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property.Name is nameof(IsMini))
        {
            HadleIsMiniChanges();
        }
        
        base.OnPropertyChanged(change);
    }

    private void HadleIsMiniChanges()
    {
        if (IsMini)
        {
            UpdateToMiniLayout();
        }
        else
        {
            UpdateToNormalLayout();
        }
    }

    private void UpdateToMiniLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,45");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        
        Grid.SetRowSpan(informationPanel, 1);
     
        Grid.SetColumn(datesAndCheckpointsPanel, 0);
        Grid.SetRow(datesAndCheckpointsPanel, 2);
        Grid.SetRowSpan(datesAndCheckpointsPanel, 1);
    
        Grid.SetColumn(timeline, 2);
        Grid.SetColumn(helperPanel, 2);
    }

    private void UpdateToNormalLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,*,10,45");
        
        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

        Grid.SetRowSpan(informationPanel, 3);
        
        Grid.SetColumn(datesAndCheckpointsPanel, 2);
        Grid.SetRow(datesAndCheckpointsPanel, 0);
        Grid.SetRowSpan(datesAndCheckpointsPanel, 3);

        Grid.SetColumn(timeline, 4);
        Grid.SetColumn(helperPanel, 4);
    }

    #region CanEdit

    public static readonly StyledProperty<bool> CanEditProperty =
        AvaloniaProperty.Register<TodoDetailsTemplateControl, bool>(nameof(CanEdit), true);

    public bool CanEdit
    {
        get => GetValue(CanEditProperty);
        set => SetValue(CanEditProperty, value);
    }

    #endregion

    #region ShowAuxillaryCommand

    public static readonly StyledProperty<ICommand> ShowAuxillaryCommandProperty =
        AvaloniaProperty.Register<TodoDetailsTemplateControl, ICommand>(nameof(ShowAuxillaryCommand), null);

    public ICommand ShowAuxillaryCommand
    {
        get => GetValue(ShowAuxillaryCommandProperty);
        set => SetValue(ShowAuxillaryCommandProperty, value);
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