using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class ShortcutFlyoutViewModel : ViewModelBase
{
    private IFileFolderPickerService FileFolderPickerService { get; }
    public ShortcutFlyoutViewModel(ICommonServices commonServices, IFileFolderPickerService fileFolderPickerService)
        : base(commonServices)
    {
        FileFolderPickerService = fileFolderPickerService;
    }
    
    [ObservableProperty]
    private ObservableCollection<ShortcutModel> shortcutTreeNodes = new();

    [ObservableProperty]
    private ObservableCollection<ShortcutModel> mostAccessedShortcuts = new();

    public async override void Unload()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            ShortcutTreeNodes = null;
            MostAccessedShortcuts = null;

        }).ConfigureAwait(false);
    }

    [RelayCommand]
    private void OnSelectionChanged()
    {
        UpdateCanExecute();
    }

    void UpdateCanExecute()
    {
        DeleteSelectionCommand.NotifyCanExecuteChanged();
        ExtractShortcutsCommand.NotifyCanExecuteChanged();
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            Task.WhenAll(
                RefreshMostAccessed(cancellationToken),
                RefreshParents(cancellationToken)),
            "تحميل الاختصارات").ConfigureAwait(false);
    }

    private async Task RefreshParents(CancellationToken cancellationToken)
    {
        var ParentStream = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<ShortcutEntity, ShortcutModel>(
                new SelectorRequestConfig<ShortcutEntity, ShortcutModel>(
                    Select: _ => new ShortcutModel(_) { HasHiddenChildren = _.Shortcuts.Any() },
                    Where: _ => _.ParentId == null),
                false), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() =>
        {
            ShortcutTreeNodes = new(ParentStream);
        }).ConfigureAwait(false);
    }

    private async Task RefreshMostAccessed(CancellationToken cancellationToken = default)
    {
        var spanStart = DateTime.Now.Subtract(new TimeSpan(7, 0, 0, 0));
        var spanEnd = DateTime.Now;

        var diff = spanEnd.Subtract(spanStart);

        var _95Bonus = spanStart.Add(diff.Divide(1.05));
        var _95BonusValue = 50;

        var _75Bonus = spanStart.Add(diff.Divide(1.25));
        var _75BonusValue = 25;

        var _50Bonus = spanStart.Add(diff.Divide(2));
        var _50BonusValue = 10;

        var _25Bonus = spanStart.Add(diff.Divide(4));
        var _25BonusValue = 5;

        var _OtherBonusValue = 5;

        var mostAccessedStream = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<ShortcutEntity, ShortcutModel>(
            new SelectorRequestConfig<ShortcutEntity, ShortcutModel>(
                Select: _ => new ShortcutModel(_),
                Where: shortcut => shortcut.AccessHistory.Count(access => access.Datetime > spanStart) > 0,
                OrderByDesc:
                new List<Expression<Func<ShortcutEntity, object>>>()
                {
                            shortcut => shortcut.AccessHistory
                            .Select(access =>
                            (access.Datetime > _95Bonus) ? _95BonusValue :
                            (access.Datetime > _75Bonus) ? _75BonusValue :
                            (access.Datetime > _50Bonus) ? _50BonusValue :
                            (access.Datetime > _25Bonus) ? _25BonusValue : _OtherBonusValue)
                            .Sum()
                },
                Take: 7,
                Skip: 0,
                AdditionalConfig: new ShortcutAdditionalConfig(GetAsTree: true, IncludeAccess: true)),
            true),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() =>
        {
            MostAccessedShortcuts = new(mostAccessedStream);
        }).ConfigureAwait(false);
    }
}