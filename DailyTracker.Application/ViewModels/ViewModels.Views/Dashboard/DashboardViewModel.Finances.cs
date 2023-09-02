namespace DailyTracker.Application.ViewModels;

public sealed partial class FinancesDashboardViewModel : GenericDashboardViewModel<FinanceModel,FinanceEntity>
{
    public override string DashboardViewName => "لوحة المعلومات الخاصة بالعمليات المالية";

    public FinancesDashboardViewModel(ICommonServices _commonServices)
        : base(_commonServices)
    {
    }

    public override void Unload()
    {
        RequiredFinances = null;

        base.Unload();
    }

    [ObservableProperty]
    private ObservableCollection<FinanceModel> requiredFinances;

    private async Task RefreshRequiredFinances(CancellationToken cancellationToken)
    {
        var _requiredFinances = _mediator.CreateStream(
            new GetEntitiesAsStreamQuery<FinanceEntity, FinanceModel>(
                new SelectorRequestConfig<FinanceEntity, FinanceModel>(
                    Select: _ => new FinanceModel().UpdateSource(_) as FinanceModel,
                    Where: _ => _.Required,
                    OrderBy: new() { _ => _.DueDate }),
                false),
            cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() =>
        {
            if (RequiredFinances is not null)
            {
                RequiredFinances.Clear();
            }
            else
            {
                RequiredFinances = new();
            }
        }).ConfigureAwait(false);

        await foreach (var requiredFinance in _requiredFinances.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            await DispatcherService.InvokeAsync(() => RequiredFinances.Add(requiredFinance)).ConfigureAwait(false);
        }

        //RequiredFinances = new(await _mediator.CreateStream(
        //    new GetEntitiesAsStreamQuery<FinanceEntity, FinanceModel>(
        //        new SelectorRequestConfig<FinanceEntity, FinanceModel>(
        //            Select: _ => new FinanceModel().UpdateSource(_) as FinanceModel,
        //            Where: _ => _.Required,
        //            OrderBy: new() { _ => _.DueDate }),
        //        false),
        //    cancellationToken).ToListAsync());
    }

    [RelayCommand(CanExecute = nameof(CanMarkFinancesAsDone))]
    private async Task MarkFinancesAsDone(IEnumerable<object> selectedItems, CancellationToken cancellationToken = default)
    {
        var _selectedFinances = selectedItems.Cast<FinanceModel>();
        if (_selectedFinances.IsNullOrEmpty())
        {
            return;
        }

        var DoneDatetimeResult = await _dialogService.InputDateTimeDialogAsync(
            "اختيار ميعاد الانهاء للعمليات المالية",
            "اختيار ميعاد الانهاء للعملية المالية",
            DateTime.Now,
            "اختيار",
            "إلغاء");

        if (!DoneDatetimeResult.IsOk)
        {
            return;
        }

        var suggestedPaid = _selectedFinances.Count() == 1 ? _selectedFinances.First().Due : 0;
        var PaidResult = await _dialogService.InputDigitDialogAsync(
            "اختيار المبلغ المدفوع",
            "اختيار المبلغ المدفوع للعمليات المالية",
            suggestedPaid,
            "اختيار",
            "إلغاء",
            2);
        
        if (!PaidResult.IsOk)
        {
            return;
        }

        await _mediator.Send(
            new UpdateEntitiesBySetPropertyCommand<FinanceEntity>(
                new BaseRequestConfig<FinanceEntity>(Where: _ => _selectedFinances.Select(model => model.Id).Contains(_.Id)),
                new PropertyCallExpressions<FinanceEntity>()
                .AddPropertyCall(_ => _.DoneDate, _ => DoneDatetimeResult.Value)
                .AddPropertyCall(_ => _.Paid ,_ => PaidResult.Value)),
            cancellationToken)
            .ConfigureAwait(false);

        await RefreshRequiredFinances(cancellationToken).ConfigureAwait(false);
    }

    private bool CanMarkFinancesAsDone(IEnumerable<object> selectedItems)
    {
        return !selectedItems.IsNullOrEmptyAs<FinanceModel>();
    }

    [RelayCommand]
    private void OnSelectedRequiredFinancesChanged()
    {
        MarkFinancesAsDoneCommand.NotifyCanExecuteChanged();
    }

    protected async override Task LoadDashboardPies(CancellationToken cancellationToken = default)
    {
        await LoadPieChartPoints(
            typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.Category)),
            typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.Paid)),
            AggregateTypes.Sum,
            cancellationToken)
            .ConfigureAwait(false);
    }

    protected async override Task LoadDashboardSeries(CancellationToken cancellationToken = default)
    {
        await LoadLineChartPoints(
            typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.Type)),
            typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.DoneDate)),
            typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.AdjustedPaid)),
            AggregateTypes.Sum,
            ChartType.Column,
            _ => _.DoneDate.HasValue,
            cancellationToken)
            .ConfigureAwait(false);
        
        await DispatcherService.InvokeAsync(() =>
        {
            if (LineChartSeries is not null && LineChartSeries.Any())
            {
                LineChartSeries.Add(
                    new ChartLineSeries(
                        "الصافي",
                        LineChartSeries
                            .Where(x => x.DisplayName != FinanceType.Transfer.ToString())
                            .SelectMany(_ => _.Points)
                            .GroupBy(_ => _.Name)
                            .Select(_ => new ChartDataPoint(_.Key, _.Sum(_group => _group.Value)))
                            .AsObservableCollection(),
                        ChartType.Column));
            }
        });
    }

    protected async override Task LoadDashboardLabels(CancellationToken cancellationToken = default)
    {
        await RefreshRequiredFinances(cancellationToken).ConfigureAwait(false);

        var _Labels = await Task.WhenAll(

                //await GetDashboardCountLabel(
                //    Resources.TotalFinancesCountLabel,
                //    _ => _.Done,
                //    _ => _.ToString(),
                //    typeof(Finances).GetProperty(nameof(Finances.Done_date)),
                //    cancellationToken),

                GetDashboardSumLabel(
                    Resources.TotalFinancesTransLabel,
                    _ => _.Type == FinanceType.Transfer && _.Done,
                   typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.Paid)),
                    _ => _.ToString(),
                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.DoneDate)),
                    cancellationToken),
                
                GetDashboardSumLabel(
                    Resources.TotalFinancesExpandLabel,
                    _ => _.Type == FinanceType.Expense && _.Done,
                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.Paid)),
                    _ => _.ToString(),
                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.DoneDate)),
                    cancellationToken),
                
                GetDashboardSumLabel(
                    Resources.TotalFinancesIncomeLabel,
                    _ => _.Type == FinanceType.Income && _.Done,
                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.Paid)),
                    _ => _.ToString(),
                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.DoneDate)),
                    cancellationToken)

                //await GetDashboardCountLabel(
                //    Resources.TotalFinancesIncomeLabel,
                //    _ => _.Required,
                //    _ => _.ToString(),
                //    typeof(Finances).GetProperty(nameof(Finances.Due_date))),

                ).ConfigureAwait(false);
        
        await DispatcherService.InvokeAsync(() => Labels = new(_Labels));
    }
}