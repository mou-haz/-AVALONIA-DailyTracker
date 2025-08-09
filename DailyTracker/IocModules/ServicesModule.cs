using System.Runtime.InteropServices;
using System.Threading;
using Avalonia.Threading;
using DailyTracker.Application.Applogs.Models;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.Services.Activation;
using DailyTracker.Application.Common.Services.FilePickerService;
using DailyTracker.Application.Common.Services.LocalizationService;
using DailyTracker.Application.Common.Services.ThemeSelectorService;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Application.Notifications.Models.NotificationModels;
using DailyTracker.Application.Process.ProcessModels;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Base.Application.Services.CloudBackup;
using DailyTracker.Base.Application.Services.NotificationService;
using DailyTracker.Base.Application.Utilities.ListViewModelHelpers;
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
using DailyTracker.Services.NotificationService;
using DryIoc;

namespace DailyTracker.Infrastructure.IocModules;

internal sealed class UriLauncher : IUriLauncher
{
    public async ValueTask LaunchUriAsync(string uri, CancellationToken cancellationToken)
    {
        Console.WriteLine(App.GetTopLevel()?.GetType().Name);
        Console.WriteLine(App.GetTopLevel()?.Launcher.GetType().Name);
        Console.WriteLine(new Uri(uri));

        var result = await App.GetTopLevel().Launcher.LaunchUriAsync(new Uri(uri)).ConfigureAwait(false);
        Console.WriteLine($"LaunchUriAsync: {result}");
    }

    public ValueTask LaunchSelfAsync(CancellationToken cancellationToken) =>
        ValueTask.CompletedTask;

    public ValueTask BringSelfToFront(CancellationToken cancellationToken)
    {
        App.GetTopLevel()?.BringIntoView();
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