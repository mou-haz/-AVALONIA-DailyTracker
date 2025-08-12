using DailyTracker.Application.Monitors;
using DailyTracker.Application.Monitors.Helpers;

namespace DailyTracker.Presentation.Utilities.Decoys;

sealed class DecoyAlertsMonitor : IAlertsMonitor
{
    public MonitorData TodosAlertData { get; }
    public MonitorData FinancesAlertData { get; }
    public ValueTask LoadAsync(bool force = false) => ValueTask.CompletedTask;
}