using System.Runtime.InteropServices;
using System.Threading;
using Avalonia.Threading;
using DailyTracker.Application.Services.Activation;
using DailyTracker.Application.Services.FilePicker;
using DailyTracker.Application.Services.Localization;
using DailyTracker.Application.Services.ThemeSelector;
using DailyTracker.Base.Application.Services.CloudBackup;
using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.Dispatcher;
using DailyTracker.Base.Application.Services.Launcher;
using DailyTracker.Base.Application.Services.Notification;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.Domain.Entities.ApplogEntities;
using DailyTracker.Domain.Entities.FinanceEntities;
using DailyTracker.Domain.Entities.NoteEntities;
using DailyTracker.Domain.Entities.NotificationEntities;
using DailyTracker.Domain.Entities.ProcessEntities;
using DailyTracker.Domain.Entities.ShortcutEntities;
using DailyTracker.Domain.Entities.TodoEntities;
using DailyTracker.Domain.Entities.WalletEntities;
using DailyTracker.Infrastructure.Services.FilePickerService;
using DailyTracker.MVVM.Applogs.Models;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource;
using DailyTracker.MVVM.Notifications.Models.NotificationModels;
using DailyTracker.MVVM.Process.ProcessModels;
using DailyTracker.MVVM.Wallet.Models;
using DailyTracker.Services.NotificationService;
using DryIoc;
using FinanceModel = DailyTracker.MVVM.Finances.Models.FinanceModels.FinanceModel;
using NoteModel = DailyTracker.MVVM.Notes.Models.NoteModel;
using ShortcutModel = DailyTracker.MVVM.Shortcut.Models.ShortcutModels.ShortcutModel;
using TodoModel = DailyTracker.MVVM.Todos.Models.TodoModels.TodoModel;

namespace DailyTracker.Infrastructure.IocModules;

public class UriLauncher : IUriLauncher
{
    public async ValueTask LaunchUriAsync(string uri, CancellationToken cancellationToken)
    {
        Console.WriteLine(App.GetTopLevel()?.GetType().Name);
        Console.WriteLine(App.GetTopLevel()?.Launcher.GetType().Name);
        Console.WriteLine(new Uri(uri));

        var result = await App.GetTopLevel().Launcher.LaunchUriAsync(new Uri(uri)).ConfigureAwait(false);
        Console.WriteLine($"LaunchUriAsync: {result}");
    }

    public virtual ValueTask LaunchSelfAsync(CancellationToken cancellationToken) =>
        ValueTask.CompletedTask;

    public virtual ValueTask BringSelfToFront(CancellationToken cancellationToken)
    {
        return ValueTask.CompletedTask;
    }

    //LaunchUriAsync("dailytracker://auth", cancellationToken);
}

internal sealed class ServicesModule : IModule
{
    public void Load(IRegistrator builder)
    {
        AvaloniaSynchronizationContext.InstallIfNeeded();

        builder.Register<IUriLauncher, UriLauncher>(Reuse.Singleton);
        //builder.Register<ICredentialService, CredentialService>(Reuse.Transient);

        builder.Register<INotificationService, NotificationService>(reuse: Reuse.Singleton);
        builder.Register<IDispatcherService, DispatcherService>(Reuse.Singleton);
        builder.Register<ILocalizationService, LocalizationService>(Reuse.Singleton);
        builder.Register<IDialogService, DialogService>(Reuse.Singleton);
        builder.Register<IThemeSelectorService, ThemeSelectorService>(Reuse.Singleton);
        builder.Register<IFileFolderPickerService, FileFolderPickerService>(Reuse.Singleton);

        builder.Register<IApplicationLifeTimeService, RestartService>(Reuse.Transient);

        builder.Register<IDataGridAsyncSourceAdapter<ApplogModel, ApplogEntity>, ApplogVirtualizingSource>(
            Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<TodoModel, TodoEntity>, TodoVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<FinanceModel, FinanceEntity>, FinanceVirtualizingSource>(
            Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<NoteModel, NoteEntity>, NoteVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<ProcessModel, ProcessEntity>, ProcessVirtualizingSource>(
            Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<ShortcutModel, ShortcutEntity>, ShortcutVirtualizingSource>(
            Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<WalletModel, WalletEntity>, WalletVirtualizingSource>(
            Reuse.Transient);
        builder
            .Register<IDataGridAsyncSourceAdapter<NotificationModel, NotificationEntity>,
                NotificationVirtualizingSource>(
                Reuse.Transient);

        builder.Register(typeof(IAsyncSourceAdapter<,>), typeof(DefaultAsyncIncrementalSource<,>), Reuse.Transient);
    }

    public static bool IsWasmRuntime() => RuntimeInformation.FrameworkDescription.Contains("WebAssembly");
}