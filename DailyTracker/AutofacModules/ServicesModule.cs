using DailyTracker.Application;

namespace DailyTracker.Infrastructure.AutofacModules;

internal sealed class ServicesModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        //if (RuntimeHelper.IsMSIX)
        //{
        //    builder.RegisterType<PackagedLocalSettingsService>().As<ILocalSettingsService>().SingleInstance();
        //}
        //else
        //{
        builder.RegisterType<DefaultLocalSettingsService>().As<ILocalSettingsService>().SingleInstance();
        //}
        //builder.Register((container, context) => LocalizationManager.Instance).As<IStringTranslator>().SingleInstance();
        //builder.RegisterType<ResourceStringLocalizer>().As<IStringLocalizer>();

        builder.RegisterType<LocalizationService>().As<ILocalizationService>().SingleInstance();

        //builder.RegisterGeneric(typeof(InfiniteAsyncSourceAdapter<,>)).As(typeof(IInfiniteAsyncSourceAdapter<,>)).InstancePerDependency();
        
        builder.RegisterGeneric(typeof(DomainEntityFilter<>))
            .InstancePerDependency();

        builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().SingleInstance();

        //builder.RegisterType<AppSettingService>().As<IAppSettingService>().SingleInstance();

        builder.RegisterType<FileService>().As<IFileService>().SingleInstance();
        
        builder.RegisterType<LoginService>().As<ILoginService>().SingleInstance();

        builder.RegisterType<DialogService>().As<IDialogService>().SingleInstance();

        builder.RegisterType<DispatcherService>().As<IDispatcherService>().SingleInstance();

        //builder.RegisterType<LogService>().As<ILogService>().SingleInstance();

        builder.RegisterType<TimeConverterService>().As<ITimeConverterService>().SingleInstance();

        // builder.RegisterInstance(new ApplicationDataStorageHelper(ApplicationData.Current)).SingleInstance();

        builder.RegisterType<DomainEventsDispatcher>().As<IDomainEventsDispatcher>().InstancePerLifetimeScope();

        builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();

        //builder.RegisterType<ThemeSelectorService>().As<IThemeSelectorService>().SingleInstance();

        builder.RegisterInstance<IMessenger>(WeakReferenceMessenger.Default).SingleInstance();

        builder.RegisterType<BackupService>().As<IBackupService>().SingleInstance();

        //builder.RegisterType<FileFolderPickerService>().As<IFileFolderPickerService>().SingleInstance();

        //builder.RegisterType<WindowHandleService>().As<IWindowHandleService>().SingleInstance();
        //builder.Register(
        //    (componentContext) =>
        //    {
        //        var result = new FileFolderPickerService();
        //        result.InitializeHWND(WindowNative.GetWindowHandle((Microsoft.UI.Xaml.Application.Current as App).Window));

        //        return result;
        //    }).As<IFileFolderPickerService>().SingleInstance();
        
        builder.RegisterType<ViewCreator>().As<IViewCreator>().SingleInstance();

        builder.RegisterType<CommonServices>().As<ICommonServices>().SingleInstance();
    }
}