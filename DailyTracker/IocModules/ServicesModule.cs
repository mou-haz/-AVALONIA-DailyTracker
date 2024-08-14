using System.Runtime.InteropServices;
using Avalonia.Threading;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Common.Services.Activation;
using DailyTracker.Application.Common.Services.LocalizationService;
using DailyTracker.Application.Common.Services.SettingService;
using DailyTracker.Application.Common.Services.ThemeSelectorService;
using DailyTracker.Base.Application.UtilityRecords.ListViewModelHelpers;
using DailyTracker.Core.IocModules;
using DailyTracker.Services;
using DryIoc;

namespace DailyTracker.Infrastructure.AutofacModules;

internal sealed class ServicesModule : IModule
{
    public void Load(IRegistrator builder)
    {
        AvaloniaSynchronizationContext.InstallIfNeeded();

        //builder.RegisterMany<DialogServiceInitializationTask>();
        if (IsWasmRuntime())
        {
            builder.Register<ILocalSettingsService, TempLocalSettingsService>(Reuse.Singleton, ifAlreadyRegistered: IfAlreadyRegistered.Replace);
        }

        builder.Register<IDispatcherService, DispatcherService>(Reuse.Singleton);
        builder.Register<ILocalizationService, LocalizationService>(Reuse.Singleton);
        builder.Register<IDialogService, DialogService>(Reuse.Singleton);
        builder.Register<IThemeSelectorService, ThemeSelectorService>(Reuse.Singleton);

        builder.Register<IApplicationLifeTimeService, RestartService>(Reuse.Transient);

        builder.Register(typeof(IAsyncSourceAdapter<,>), typeof(VirtualizingSource<,>), Reuse.Transient);
        //builder.Register(typeof(IAsyncSourceAdapter<,>), typeof(DefaultAsyncIncrementalSource<,>), Reuse.Transient);

        builder.Register(typeof(ModelItemsSource<,>), Reuse.Transient);
    }

    public bool IsWasmRuntime()
    {
        return RuntimeInformation.FrameworkDescription.Contains("WebAssembly");
    }
}