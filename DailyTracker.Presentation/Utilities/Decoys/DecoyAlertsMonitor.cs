using DailyTracker.Application.Notifications.Monitors.AlertsMonitor;
using DailyTracker.Application.Notifications.Monitors.Helpers;

namespace DailyTracker.Presentation.Utilities.Decoys;

sealed class DecoyAlertsMonitor : IAlertsMonitor
{
    public MonitorData TodosAlertData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));

    public MonitorData FinancesAlertData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));
    
    public ValueTask LoadAsync(bool force = false) => ValueTask.CompletedTask;
}