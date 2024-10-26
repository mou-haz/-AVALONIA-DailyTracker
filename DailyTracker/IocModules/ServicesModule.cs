using System.Runtime.InteropServices;
using Avalonia.Threading;
using DailyTracker.Application.Applogs.ApplogModel;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Common.Services.Activation;
using DailyTracker.Application.Common.Services.FilePickerService;
using DailyTracker.Application.Common.Services.LocalizationService;
using DailyTracker.Application.Common.Services.SettingService;
using DailyTracker.Application.Common.Services.ThemeSelectorService;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Application.Notifications.Models.NotificationModel;
using DailyTracker.Application.Process.ProcessModels;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Base.Application.Services.NotificationService;
using DailyTracker.Base.Application.Utilities.ListViewModelHelpers;
using DailyTracker.Base.Domain.DataSourceFactory;
using DailyTracker.Core.IocModules;
using DailyTracker.Domain.Entities.ApplogEntity;
using DailyTracker.Domain.Entities.FinanceEntity;
using DailyTracker.Domain.Entities.NoteEntity;
using DailyTracker.Domain.Entities.NotificationEntity;
using DailyTracker.Domain.Entities.ProcessEntity;
using DailyTracker.Domain.Entities.ShortcutEntity;
using DailyTracker.Domain.Entities.TodoEntity;
using DailyTracker.Domain.Entities.WalletEntity;
using DailyTracker.Infrastructure.Services.FilePickerService;
using DailyTracker.Persistance.DbSource;
using DailyTracker.Services;
using DailyTracker.Services.NotificationService;
using DryIoc;

namespace DailyTracker.Infrastructure.AutofacModules;

internal sealed class ServicesModule : IModule
{
    public void Load(IRegistrator builder)
    {
        AvaloniaSynchronizationContext.InstallIfNeeded();

        //builder.RegisterMany<DialogServiceInitializationTask>();
        //if (IsWasmRuntime())
        {
            // Console.WriteLine("WASM Settings Loaded!");
            // Debug.WriteLine("WASM Settings Loaded!");
            //
            // builder.Register<ILocalSettingsService, TempLocalSettingsService>(Reuse.Singleton,
            //     ifAlreadyRegistered: IfAlreadyRegistered.Replace);

            /*
            builder.Register(typeof(SqliteWasmDbContextFactory<>), reuse: Reuse.Transient);

            builder.RegisterDelegate<ILocalSettingsService, IDataStorageFactory,
                    SqliteWasmDbContextFactory<PersistanceDbContext>, PersistanceDbContext>(
                     (localSettingService, _dataStorageFactory, wasmHelper) =>
                    {
                        var _dataProviderType = localSettingService.DataProviderType;
                        var _connectionString = localSettingService.SQLConnectionString;

                        var context = wasmHelper.CreateDbContextAsync().Result;
                        if (_dataProviderType is null || string.IsNullOrWhiteSpace(_connectionString))
                        {
                            return null;
                        }

                        return _dataStorageFactory.GetDataStorage(_dataProviderType.Value, _connectionString) as
                            PersistanceDbContext;
                    },
                    //reuse: Reuse.Scoped
                    reuse: Reuse.Transient
                );
        
            builder.Register<LoggingDbContext>(reuse: Reuse.Transient);*/
        }

        builder.Register<INotificationService, NotificationService>(reuse: Reuse.Singleton);
        builder.Register<IDispatcherService, DispatcherService>(Reuse.Singleton);
        builder.Register<ILocalizationService, LocalizationService>(Reuse.Singleton);
        builder.Register<IDialogService, DialogService>(Reuse.Singleton);
        builder.Register<IThemeSelectorService, ThemeSelectorService>(Reuse.Singleton);
        builder.Register<IFileFolderPickerService, FileFolderPickerService>(Reuse.Singleton);

        builder.Register<IApplicationLifeTimeService, RestartService>(Reuse.Transient);

        //builder.Register(typeof(IAsyncSourceAdapter<,>), typeof(VirtualizingSource<,>), Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<ApplogModel, ApplogEntity>, ApplogVirtualizingSource>(Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<TodoModel, TodoEntity>, TodoVirtualizingSource>(Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<FinanceModel, FinanceEntity>, FinanceVirtualizingSource>(Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<NoteModel, NoteEntity>, NoteVirtualizingSource>(Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<ProcessModel, ProcessEntity>, ProcessVirtualizingSource>(Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<ShortcutModel, ShortcutEntity>, ShortcutVirtualizingSource>(
            Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<WalletModel, WalletEntity>, WalletVirtualizingSource>(Reuse.Transient);
        builder.Register<IAsyncSourceAdapter<NotificationModel, NotificationEntity>, NotificationVirtualizingSource>(
            Reuse.Transient);

        //builder.Register(typeof(IAsyncSourceAdapter<,>), typeof(DefaultAsyncIncrementalSource<,>), Reuse.Transient);
    }

    public static bool IsWasmRuntime()
    {
        return RuntimeInformation.FrameworkDescription.Contains("WebAssembly");
    }
}