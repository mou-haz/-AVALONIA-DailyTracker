using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Process.ProcessModels;
using DailyTracker.Base.Domain.Enums.ProcessOutputs;
using DailyTracker.Domain.Entities.ProcessEntities;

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