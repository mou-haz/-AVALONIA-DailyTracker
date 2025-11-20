using DailyTracker.Base.Domain.Enums.Process;
using DailyTracker.Domain.Entities.Process;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Process.ProcessModels;

namespace DailyTracker;

public sealed class ProcessFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<ProcessModel, ProcessEntity>
{
    public ProcessFlatTreeGridSource(SourceWithIndexMonitor<ProcessModel, ProcessEntity> items) : base(items)
    {
        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<ProcessModel, string>(
                    LocalizationManager.Instance["ProcessDisplayName"],
                    model => model.Name,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ProcessModel>(new GridLength(300))),
                [nameof(ProcessEntity.Name)]),

            RegisterColumn(
                new TextColumn<ProcessModel, string>(
                    LocalizationManager.Instance["ProcessName"],
                    model => model.Processname,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ProcessModel>(new GridLength(300))),
                [nameof(ProcessEntity.Processname)]),

            RegisterColumn(
                new TextColumn<ProcessModel, ProcessOutput>(
                    LocalizationManager.Instance["ProcessOutput"],
                    model => model.NoOutput,
                    width: GridLength.Auto,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ProcessModel>(new GridLength(300))),
                [nameof(ProcessEntity.NoOutput)]),
        ]);
    }
}