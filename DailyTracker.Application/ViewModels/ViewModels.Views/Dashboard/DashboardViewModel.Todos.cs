using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class TodosDashboardViewModel : GenericDashboardViewModel<TodoModel, TodoEntity>
{
    private ITimeConverterService TimeConverterService { get; }

    public override string DashboardViewName => "لوحة المعلومات الخاصة بالمهام";

    public TodosDashboardViewModel(ICommonServices _commonServices, ITimeConverterService timeConverterService)
        : base(_commonServices) => TimeConverterService = timeConverterService;

    public override void Unload()
    {
        RequiredTodos = null;

        base.Unload();
    }

    [ObservableProperty]
    private ObservableCollection<TodoModel> requiredTodos;

    private async Task RefreshRequiredTodos(CancellationToken cancellationToken)
    {
        var _requiredTodos = _mediator.CreateStream(
            new GetEntitiesAsStreamQuery<TodoEntity, TodoModel>(
                new SelectorRequestConfig<TodoEntity, TodoModel>(
                    Select: _ => new TodoModel().UpdateSource(_) as TodoModel,
                    Where: _ => _.Required,
                    OrderBy: new() { _ => _.DueDate }),
                false),
            cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() =>
        {
            if (RequiredTodos is not null)
            {
                RequiredTodos.Clear();
            }
            else
            {
                RequiredTodos = new();
            }
        }).ConfigureAwait(false);

        await foreach (var requiredTodo in _requiredTodos.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            await DispatcherService.InvokeAsync(() => RequiredTodos.Add(requiredTodo)).ConfigureAwait(false);
        }
    }

    private async Task RefreshRequiredTodos2(CancellationToken cancellationToken)
    {
        await DispatcherService.InvokeAsync(async () => RequiredTodos = new(await _mediator.CreateStream(
            new GetEntitiesAsStreamQuery<TodoEntity, TodoModel>(
                new SelectorRequestConfig<TodoEntity, TodoModel>(
                    Select: _ => new TodoModel().UpdateSource(_) as TodoModel,
                    Where: _ => _.Required,
                    OrderBy: new() { _ => _.DueDate }),
                false),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false)));
    }

    private async Task RefreshRequiredTodos3(CancellationToken cancellationToken)
    {
        var _requiredTodos = await _mediator.CreateStream(
            new GetEntitiesAsStreamQuery<TodoEntity, TodoModel>(
                new SelectorRequestConfig<TodoEntity, TodoModel>(
                    Select: _ => new TodoModel().UpdateSource(_) as TodoModel,
                    Where: _ => _.Required,
                    OrderBy: new() { _ => _.DueDate }),
                false),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => RequiredTodos = new(_requiredTodos));
    }

    [RelayCommand(CanExecute =nameof(CanMarkTodosAsDone))]
    private async Task MarkTodosAsDone(IEnumerable<object> selectedItems,CancellationToken cancellationToken =default)
    {
        var _selectedTodos = selectedItems.Cast<TodoModel>();
        if (_selectedTodos.IsNullOrEmpty())
        {
            return;
        }

        var DoneDatetimeResult = await _dialogService.InputDateTimeDialogAsync(
            "اختيار ميعاد الانهاء للمهام",
            "اختيار ميعاد الانهاء للمهام",
            DateTime.Now,
            "اختيار",
            "إلغاء");

        if (!DoneDatetimeResult.IsOk)
        {
            return;
        }

        await _mediator.Send(
            new UpdateEntitiesBySetPropertyCommand<TodoEntity>(
                new BaseRequestConfig<TodoEntity>(Where: _ => _selectedTodos.Select(model => model.Id).Contains(_.Id)),
                new PropertyCallExpressions<TodoEntity>().AddPropertyCall(_ => _.DoneDate, _ => DoneDatetimeResult.Value)),
            cancellationToken)
            .ConfigureAwait(false);
        
        await RefreshRequiredTodos(cancellationToken).ConfigureAwait(false);
    }

    private bool CanMarkTodosAsDone(IEnumerable<object> selectedItems)
    {
        return !selectedItems.IsNullOrEmptyAs<TodoModel>();
    }

    [RelayCommand]
    private void OnSelectedRequiredTodosChanged()
    {
        MarkTodosAsDoneCommand.NotifyCanExecuteChanged();
    }

    protected async override Task LoadDashboardPies(CancellationToken cancellationToken = default)
    {
        await LoadPieChartPoints(
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Category)),
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Duration)),
            AggregateTypes.Sum,
            cancellationToken)
            .ConfigureAwait(false);
    }

    protected async override Task LoadDashboardSeries(CancellationToken cancellationToken = default)
    {
        await LoadLineChartPoints(
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Category)),
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.StartDate)),
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Duration)),
            AggregateTypes.Sum,
            ChartType.SPline,
            null,
            cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    protected async override Task LoadDashboardLabels(CancellationToken cancellationToken = default)
    {
        await RefreshRequiredTodos(cancellationToken).ConfigureAwait(false);

        var _labels = await Task.WhenAll(

            GetDashboardCountLabel(
                Resources.TotalTodosLabel,
                null,
                _ => _.ToString(),
                typeof(TodoEntity).GetProperty(nameof(TodoEntity.StartDate)),
                cancellationToken),

            GetDashboardSumLabel(
                Resources.TotalTodosDurationLabel,
                null,
                typeof(TodoEntity).GetProperty(nameof(TodoEntity.Duration)),
                TimeConverterService.GetString,
                typeof(TodoEntity).GetProperty(nameof(TodoEntity.StartDate)),
                cancellationToken),

            GetDashboardCountLabel(
                Resources.RequiredTodosLabel,
                _ => _.Required,
                _ => _.ToString(),
                typeof(TodoEntity).GetProperty(nameof(TodoEntity.StartDate)),
                cancellationToken)
            ).ConfigureAwait(false);
        
        await DispatcherService.InvokeAsync(() => Labels = new(_labels)).ConfigureAwait(false);
    }
}