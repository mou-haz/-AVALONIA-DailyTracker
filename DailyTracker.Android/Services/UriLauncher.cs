using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Net;
using Android.Widget;
using AndroidX.Core.App;
using Avalonia.Controls;
using Avalonia.Labs.Notifications;
using DailyTracker.Base.Application.Services.Activation;
using DailyTracker.MVVM.TitleBar;
using Uri = Android.Net.Uri;

namespace DailyTracker.Services;
internal sealed class UriLauncher(Context context, IStartupControl startupControl) : Infrastructure.IocModules.UriLauncher(startupControl)
{
    public override ValueTask BringSelfToFront(CancellationToken cancellationToken)
    {
        var notification = NativeNotificationManager.Current?.CreateNotification("Some Title");

        var act = new NativeNotificationAction("Button 1", "Tag");

        notification.Title = "Title";
        notification.Message = "Go To App";

        notification.SetActions([act]);
        notification.Show();

        // Configure intent for special "launcher" behavior
        Intent notifyIntent = new Intent(context, typeof(MainActivity));
        notifyIntent.SetAction(Intent.ActionMain);
        notifyIntent.AddCategory(Intent.CategoryLauncher);
        notifyIntent.AddFlags(ActivityFlags.NewTask);

        // Create PendingIntent using this instance
        PendingIntent? pendingIntent = PendingIntent.GetActivity(
            context, 0, notifyIntent, PendingIntentFlags.UpdateCurrent |
            PendingIntentFlags.Immutable);

        // Setup the notification object with the PendingIntent
        Notification notif = new NotificationCompat.Builder(context,"1001")
            .SetContentIntent(pendingIntent) // make sure to set the pending intent
            .Build();

        Notification notif1 = new NotificationCompat.Builder(context, "reply")
           .SetContentIntent(pendingIntent) // make sure to set the pending intent
           .Build();
        Notification notif2 = new NotificationCompat.Builder(context, TitlebarViewModel.AlertsNotificationsKey)
                   .SetContentIntent(pendingIntent) // make sure to set the pending intent
                   .Build();

        Intent inte = new Intent(context, typeof(MainActivity));
        inte.SetFlags(ActivityFlags.ReorderToFront | ActivityFlags.ReceiverForeground);
        context.StartActivity(inte);
        
        return ValueTask.CompletedTask;
        var selfIntent = new Intent(Intent.ActionView, Uri.Parse(@"dailytracker://auth"));

        selfIntent.AddFlags(ActivityFlags.BroughtToFront | ActivityFlags.ReceiverForeground);
        selfIntent.SetAction(Intent.ActionView);
        //selfIntent.AddCategory(Intent.CategoryDefault);
        //selfIntent.AddCategory(Intent.CategoryBrowsable);
        //selfIntent.Categories?.Add(Intent.CategoryLauncher);
        context.StartActivity(selfIntent);

        Debug.WriteLine("DailyTracker", $"OnNewIntent called with URI: {selfIntent?.DataString}, Cat: {selfIntent?.Categories}, Action: {selfIntent?.Action}, Flags: {selfIntent?.Flags}");
        Console.WriteLine("DailyTracker", $"OnNewIntent called with URI: {selfIntent?.DataString}, Cat: {selfIntent?.Categories}, Action: {selfIntent?.Action}, Flags: {selfIntent?.Flags}");

        var flag = false;
        if (flag)
        {
            PackageManager pm = context.PackageManager;
            Intent intent = pm.GetLaunchIntentForPackage(context.PackageName);

            if (intent != null)
            {
                intent.SetFlags(ActivityFlags.NewTask | ActivityFlags.SingleTop);
                context.StartActivity(intent);
            }
        }

//        if (flag)
//        {
//            var pendingIntent = PendingIntent.GetActivity(
//    context,
//    0,
//    new Intent(context, typeof(MainActivity))
//        .SetFlags(ActivityFlags.NewTask | ActivityFlags.ClearTop),
//    PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable
//);

//            var builder = new NotificationCompat.Builder(context, new Notification()
//            {
//                Icon = Resource.Drawable.Icon,
//                ContentIntent = pendingIntent,
//            })
//                .SetContentTitle("Test Notification")
//    .SetContentText("Tap to bring DailyTracker to front")
//    .SetAutoCancel(true)
//    .SetContentIntent(pendingIntent);

//            NotificationManagerCompat.From(context).Notify(1001, builder.Build());
//        }

        if (flag)
        {
           
        }
        return base.BringSelfToFront(cancellationToken);
    }
}