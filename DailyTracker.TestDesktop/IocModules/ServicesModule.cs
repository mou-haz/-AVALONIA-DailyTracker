using System.Runtime.InteropServices;
using Avalonia.Threading;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Application.Services;
using DailyTracker.Application.Services.Activation;
using DailyTracker.Application.Services.FilePicker;
using DailyTracker.Application.Services.Localization;
using DailyTracker.Application.Services.ThemeSelector;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.DialogService;
using DailyTracker.Base.Application.Services.Dispatcher;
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
using DailyTracker.Infrastructure.Services;
using DailyTracker.Infrastructure.Services.FilePickerService;
using DailyTracker.MVVM.Applogs.Models;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource;
using DailyTracker.MVVM.Finances.Models.FinanceModels;
using DailyTracker.MVVM.Notes.Models;
using DailyTracker.MVVM.Notifications.Models.NotificationModels;
using DailyTracker.MVVM.Process.ProcessModels;
using DailyTracker.MVVM.Shortcut.Models.ShortcutModels;
using DailyTracker.MVVM.Todos.Models.TodoModels;
using DailyTracker.MVVM.Wallet.Models;
using DailyTracker.Services.NotificationService;
using DryIoc;

namespace DailyTracker.Infrastructure.IocModules;

internal sealed class ServicesModule : IModule
{
    public void Load(IRegistrator builder)
    {
        AvaloniaSynchronizationContext.InstallIfNeeded();
        
        builder.Register<INotificationService, NotificationService>(reuse: Reuse.Singleton);
        builder.Register<IDispatcherService, DispatcherService>(Reuse.Singleton);
        builder.Register<ILocalizationService, LocalizationService>(Reuse.Singleton);
        builder.Register<IDialogService, DialogService>(Reuse.Singleton);
        builder.Register<IThemeSelectorService, ThemeSelectorService>(Reuse.Singleton);
        builder.Register<IFileFolderPickerService, FileFolderPickerService>(Reuse.Singleton);

        builder.Register<IApplicationLifeTimeService, RestartService>(Reuse.Transient);

        builder.Register<IDataGridAsyncSourceAdapter<ApplogModel, ApplogEntity>, ApplogVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<TodoModel, TodoEntity>, TodoVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<FinanceModel, FinanceEntity>, FinanceVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<NoteModel, NoteEntity>, NoteVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<ProcessModel, ProcessEntity>, ProcessVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<ShortcutModel, ShortcutEntity>, ShortcutVirtualizingSource>(
            Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<WalletModel, WalletEntity>, WalletVirtualizingSource>(Reuse.Transient);
        builder.Register<IDataGridAsyncSourceAdapter<NotificationModel, NotificationEntity>, NotificationVirtualizingSource>(
            Reuse.Transient);

        builder.Register(typeof(IAsyncSourceAdapter<,>), typeof(DefaultAsyncIncrementalSource<,>), Reuse.Transient);
    }

    public static bool IsWasmRuntime() => RuntimeInformation.FrameworkDescription.Contains("WebAssembly");
}