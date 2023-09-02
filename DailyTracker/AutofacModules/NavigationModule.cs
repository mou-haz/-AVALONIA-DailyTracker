using Autofac;
using DailyTracker.Application.Services.Navigation;
using DailyTracker.Application.ViewModels;
using DailyTracker.Base.Application.Services;
//using DailyTracker.Infrastructure.Services.Navigation;

namespace DailyTracker.Infrastructure.AutofacModules;

internal sealed class NavigationModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<PageService>().As<IPageService>().SingleInstance();
        ////builder.RegisterType<NavigationViewService>().As<INavigationViewService>().SingleInstance();
        builder.RegisterType<NavigationService>().As<INavigationService>().SingleInstance();
        builder.RegisterType<NavigationService>().As<INavigationInstance>().InstancePerDependency();

        //builder.RegisterType<StartWindow>().AsSelf().As<Window>().SingleInstance();

        //builder.RegisterType<ShellView>().SingleInstance();

        //builder.RegisterType<ShellViewModel>().InstancePerDependency();
        //builder.RegisterType<DashboardViewModel>().InstancePerDependency();
        //builder.RegisterType<CustomersViewModel>().InstancePerDependency();
        //builder.RegisterType<OrdersViewModel>().InstancePerDependency();
        //builder.RegisterType<ActivityLogViewModel>().InstancePerDependency();
        //builder.RegisterType<SettingsViewModel>().InstancePerDependency();
        //builder.RegisterType<ProductsViewModel>().SingleInstance();
        //builder.RegisterType<ProductViewModel>().InstancePerDependency();
        builder.RegisterGeneric(typeof(GenericChartFlyoutViewModel<,>)).InstancePerDependency();

        builder.RegisterType<ChartFlyoutViewModelBase2>().InstancePerDependency();
        
        builder.RegisterType<DashboardViewModel>().InstancePerDependency();
        builder.RegisterType<TodosDashboardViewModel>().InstancePerDependency();
        builder.RegisterType<FinancesDashboardViewModel>().InstancePerDependency();
        builder.RegisterType<NotesDashboardViewModel>().InstancePerDependency();

        builder.RegisterType<TodoViewModel>().InstancePerDependency();
        builder.RegisterType<TodoGridListViewModel>().InstancePerDependency();
        builder.RegisterType<TodoDataGridListViewModel>().InstancePerDependency();
        builder.RegisterType<TodoDetailsViewModel>().InstancePerDependency();
        builder.RegisterType<TodoAuxillaryViewModel>().InstancePerDependency();
        builder.RegisterType<TodoSchedulerViewModel>().InstancePerDependency();

        builder.RegisterType<FinanceViewModel>().InstancePerDependency();
        builder.RegisterType<FinanceGridListViewModel>().InstancePerDependency();
        builder.RegisterType<FinanceDataGridListViewModel>().InstancePerDependency();
        builder.RegisterType<FinanceDetailsViewModel>().InstancePerDependency();
        builder.RegisterType<FinanceAuxillaryViewModel>().InstancePerDependency();

        builder.RegisterType<WalletViewModel>().InstancePerDependency();
        builder.RegisterType<WalletGridListViewModel>().InstancePerDependency();
        builder.RegisterType<WalletDataGridListViewModel>().InstancePerDependency();
        builder.RegisterType<WalletDetailsViewModel>().InstancePerDependency();

        builder.RegisterType<ProcessViewModel>().InstancePerDependency();
        builder.RegisterType<ProcessGridListViewModel>().InstancePerDependency();
        builder.RegisterType<ProcessDataGridListViewModel>().InstancePerDependency();
        builder.RegisterType<ProcessDetailsViewModel>().InstancePerDependency();

        builder.RegisterType<NoteViewModel>().InstancePerDependency();
        builder.RegisterType<NoteGridListViewModel>().InstancePerDependency();
        builder.RegisterType<NoteDataGridListViewModel>().InstancePerDependency();
        builder.RegisterType<NoteDetailsViewModel>().InstancePerDependency();
        builder.RegisterType<NoteAuxillaryViewModel>().InstancePerDependency();

        builder.RegisterType<ShortcutViewModel>().InstancePerDependency();
        builder.RegisterType<ShortcutGridListViewModel>().InstancePerDependency();
        builder.RegisterType<ShortcutDataGridListViewModel>().InstancePerDependency();
        builder.RegisterType<ShortcutDetailsViewModel>().InstancePerDependency();
        builder.RegisterType<ShortcutAuxillaryViewModel>().InstancePerDependency();
        builder.RegisterType<ShortcutFlyoutViewModel>().InstancePerDependency();

        builder.RegisterType<NotificationViewModel>().InstancePerDependency();
        builder.RegisterType<NotificationGridListViewModel>().InstancePerDependency();
        builder.RegisterType<NotificationDataGridListViewModel>().InstancePerDependency();
        builder.RegisterType<NotificationDetailsViewModel>().InstancePerDependency();
        builder.RegisterType<NotificationAuxillaryViewModel>().InstancePerDependency();
        builder.RegisterType<NotificationFlyoutViewModel>().InstancePerDependency();

        builder.RegisterType<AppLogsViewModel>().InstancePerDependency();
        builder.RegisterType<ApplogDataGridListViewModel>().InstancePerDependency();

        builder.RegisterType<WelcomeViewModel>().InstancePerDependency();
        builder.RegisterType<WelcomeViewModel>().InstancePerDependency();
        
        builder.RegisterType<Application.ViewModels.SettingsViewModel>().InstancePerDependency();
        builder.RegisterType<DatabaseSettingsViewModel>().InstancePerDependency();
        builder.RegisterType<LoginSettingsViewModel>().InstancePerDependency();
        builder.RegisterType<GeneralSettingsViewModel>().InstancePerDependency();
        builder.RegisterType<PersonalInformationSettingsViewModel>().InstancePerDependency();
        builder.RegisterType<ValidateConnectionViewModel>().InstancePerDependency();
        //builder.RegisterType<CreateDatabaseViewModel>().InstancePerDependency();

        builder.RegisterType<TitlebarViewModel>().InstancePerDependency();
        builder.RegisterType<LoginViewModel>().InstancePerDependency();

        builder.RegisterType<ShellViewModel>().InstancePerDependency();
        builder.RegisterType<MainShellViewModel>().InstancePerDependency();

        builder.RegisterType<MainTabViewModel>().InstancePerDependency();
        builder.RegisterType<MainTabsHolderViewModel>().InstancePerDependency();

        builder.RegisterType<AuxTabViewModel>().InstancePerDependency();
        builder.RegisterType<AuxTabsHolderViewModel>().InstancePerDependency();

        builder.RegisterGeneric(typeof(ChartFlyoutHandler<>)).InstancePerDependency();
       
        builder.RegisterType<MainView>().InstancePerDependency();
    }
}