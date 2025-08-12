using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;
using DailyTracker.Base.Application.Services.Notification;
using DailyTracker.Base.Application.Services.Notification.ActionNotifications;

namespace DailyTracker.Aval.TESTING.NotificationTest;

public sealed partial class NotificationControlTest : UserControl
{
    private readonly INotificationService notificationService;

    public NotificationControlTest()
    {
        InitializeComponent();

        notificationService = Ioc.Default.GetRequiredService<INotificationService>();
        notificationService.UpdateRoot(notificationControl);
    }
    
    [RelayCommand]
    private Task TestNotification()
    {
        return notificationService.ShowActionAsync(ActionNotification).AsTask();
    }

    private ActionNotification actionNotification;
    public ActionNotification ActionNotification
    {
        get
        {
            return new ActionNotification(
            "Test",
            "some Content",
            new ButtonSettings("OK", System.Drawing.Color.DarkRed, System.Drawing.Color.Azure, new AsyncRelayCommand(OK)),
             TimeSpan.FromSeconds(15),
             NotificationSeverity: NotificationSeverity.Error
            /*,
             TimeSpan.FromMinutes(5),
            new ButtonSettings("NO", System.Drawing.Color.AliceBlue, new RelayCommand(NO))*/);

            //return actionNotification;
        }
    }

    private Task OK()
    {
        return notificationService.ShowActionAsync(new ActionNotification(
             "Test 457878",
             "Information",
             new ButtonSettings("OK", System.Drawing.Color.Violet, System.Drawing.Color.Green, new AsyncRelayCommand(OK)),
             TimeSpan.FromSeconds(15),
             new ButtonSettings("Information", System.Drawing.Color.Yellow, System.Drawing.Color.Red, new AsyncRelayCommand(NO)),
             NotificationSeverity.Warning))
             .AsTask();
    }

    private Task NO()
    {
        return notificationService.ShowActionAsync(new ActionNotification(
                  "Test 457878",
                  "Success",
                  new ButtonSettings("OK", System.Drawing.Color.Violet, System.Drawing.Color.Green, new AsyncRelayCommand(OK)),
                  TimeSpan.FromSeconds(15),
                  new ButtonSettings("Success", System.Drawing.Color.Yellow, System.Drawing.Color.Red, new AsyncRelayCommand(NO2)),
                  NotificationSeverity.Information))
                  .AsTask();
    }

    private Task NO2()
    {
        return notificationService.ShowActionAsync(new ActionNotification(
                  "Test 457878",
                  "Success",
                  new ButtonSettings("OK", System.Drawing.Color.Violet, System.Drawing.Color.Green, new AsyncRelayCommand(OK)),
                  TimeSpan.FromSeconds(15),
                  new ButtonSettings("NO", System.Drawing.Color.Yellow, System.Drawing.Color.Red, new AsyncRelayCommand(NO2)),
                  NotificationSeverity.Success))
                  .AsTask();
    }

}
