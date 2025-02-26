using CommunityToolkit.Mvvm.ComponentModel;
using DailyTracker.Application.Applogs;
using DailyTracker.Application.Applogs.Models;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.GenericDataGridViewModel;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.GenericGridListViewModel;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;
using DailyTracker.Application.Dashboard;
using DailyTracker.Application.Dashboard.TodosDashboard;
using DailyTracker.Application.Finances.ViewModels.HomeViewModel;
using DailyTracker.Application.Login;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Application.Notes.ViewModels.DetailsViewModel;
using DailyTracker.Application.Notes.ViewModels.HomeViewModel;
using DailyTracker.Application.Notes.ViewModels.ListViewModels;
using DailyTracker.Application.Notifications.Models.NotificationModels;
using DailyTracker.Application.Notifications.ViewModel.DetailsViewModel;
using DailyTracker.Application.Notifications.ViewModel.HomeViewModel;
using DailyTracker.Application.Notifications.ViewModel.ListViewModels;
using DailyTracker.Application.Process.ProcessModels;
using DailyTracker.Application.Process.ViewModel.DetailsViewModel;
using DailyTracker.Application.Process.ViewModel.HomeViewModel;
using DailyTracker.Application.Process.ViewModel.ListViewModels;
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;
using DailyTracker.Application.Settings.ViewModels.GeneralSettings;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Shortcut.ViewModels.DetailsViewModel;
using DailyTracker.Application.Shortcut.ViewModels.HomeViewModel;
using DailyTracker.Application.Shortcut.ViewModels.ListViewModels;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Application.Todos.ViewModels.ChartViewModel;
using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;
using DailyTracker.Application.Todos.ViewModels.HomeViewModel;
using DailyTracker.Application.Todos.ViewModels.ListViewModels;
using DailyTracker.Application.Todos.ViewModels.SchedulerViewModel;
using DailyTracker.Application.Todos.ViewModels.TrackingViewModel;
using DailyTracker.Application.ViewHolders.Shell.MainShellViewModel;
using DailyTracker.Application.Wallet.ViewModels.DetailsViewModel;
using DailyTracker.Application.Wallet.ViewModels.HomeViewModel;
using DailyTracker.Application.Wallet.ViewModels.ListViewModels;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Application.Welcome;
using DailyTracker.Base.Application.Utilities.Navigation.NavigableInterfaces;
using DailyTracker.Base.Application.ViewModels.Base.ShellViewModel;
using DailyTracker.Base.Application.ViewModels.ChartViewModelBase;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.Domain.Entities.ApplogEntities;
using DailyTracker.Domain.Entities.FinanceEntities;
using DailyTracker.Domain.Entities.NoteEntities;
using DailyTracker.Domain.Entities.NotificationEntities;
using DailyTracker.Domain.Entities.ProcessEntities;
using DailyTracker.Domain.Entities.ShortcutEntities;
using DailyTracker.Domain.Entities.TodoEntities;
using DailyTracker.Domain.Entities.WalletEntities;
using DailyTracker.Presentation.Views;
using DryIoc;
using FinanceDataGridListViewModel = DailyTracker.Application.Finances.ViewModels.ListViewModels.FinanceDataGridListViewModel;
using FinanceDetailsViewModel = DailyTracker.Application.Finances.ViewModels.DetailsViewModel.FinanceDetailsViewModel;
using FinanceGridListViewModel = DailyTracker.Application.Finances.ViewModels.ListViewModels.FinanceGridListViewModel;
using FinanceModel = DailyTracker.Application.Finances.Models.FinanceModels.FinanceModel;
using FinancesDashboardViewModel = DailyTracker.Application.Dashboard.FinancesDashboard.FinancesDashboardViewModel;
using LoginSettingsViewModel = DailyTracker.Application.Settings.ViewModels.LoginSettings.LoginSettingsViewModel;
using SettingsViewModel = DailyTracker.Application.Settings.ViewModels.HomeViewModel.SettingsViewModel;

namespace DailyTracker.Infrastructure.IocModules;

internal sealed class NavigationModule : IModule
{
    public void Load(IRegistrator builder)
    {
        builder.Register<IPageService, PageService>(reuse: Reuse.Singleton);

        builder.Register<INavigationService, NavigationService>(reuse: Reuse.Singleton);
        builder.Register<INavigationInstance, NavigationService>(reuse: Reuse.Transient);

        builder.Register<ShellView>(Reuse.Singleton);
        builder.Register<MainShellView>(Reuse.Transient);

        builder.Register<LoginView>(Reuse.Transient);
        builder.Register<MainTabHolderPage>(Reuse.Transient);
        builder.Register<AuxTabHolderPage>(Reuse.Transient);
        builder.Register<DashboardPage>(Reuse.Transient);
        builder.Register<AppLogsPage>(Reuse.Transient);

        builder.RegisterInstance(GetStartupControl());

        //Pages Registrations
        RegisterPages();
        //End Pages Registration
    }

    static IStartupControl GetStartupControl()
    {
        var _current = Avalonia.Application.Current;
        if (_current is IStartupControl _startup)
        {
            return _startup;
        }

        throw new ArgumentException("Current App doesn't implement IStartupControl");
    }

    private void RegisterPages()
    {
        PageService.Configure<ChartFlyoutViewModelBase, ChartFlyoutPage>(true);

        PageService.Configure<LoginViewModel, LoginView>();
        PageService.Configure<WelcomeViewModel, WelcomeView>();
        PageService.Configure<PersonalInformationSettingsViewModel, PersonalInformationPage>();

        PageService.Configure<ShellViewModel, ShellView>();
        PageService.Configure<MainShellViewModel, MainShellView>();

        PageService.Configure<FinanceViewModel, FinancePage>();
        PageService.Configure<FinanceDetailsViewModel, FinanceView>();
        PageService.Configure<FinanceGridListViewModel, FinanceListView>();
        PageService.Configure<FinanceDataGridListViewModel, FinanceDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<FinanceModel, FinanceEntity>, FinanceDataGridListView>();
        PageService.Configure<GenericListViewModel<FinanceModel, FinanceEntity>, FinanceListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<FinanceModel
                , FinanceEntity>, FinanceView>();


        PageService.Configure<TodoViewModel, TodoPage>();
        PageService.Configure<TodoDetailsViewModel, TodoView>();
        PageService.Configure<TodoDataGridListViewModel, TodoDataGridListView>();
        PageService.Configure<TodoGridListViewModel, TodoListView>();
        //PageService.Configure<TodoGridListViewModel2, TodoGridListView>();
        PageService.Configure<GenericDataGridViewModel<TodoModel, TodoEntity>, TodoDataGridListView>();
        PageService.Configure<GenericListViewModel<TodoModel, TodoEntity>, TodoListView>();
        PageService.Configure<TodoSchedulerViewModel, TodoTimelineSchedulerPage>();
        //Configure<GenericListViewModel<TodoModel,TodoEntity>, TodoGridListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<TodoModel,
                TodoEntity>, TodoView>();
        PageService.Configure<TodoChartViewModel, ChartFlyoutPage>();
        PageService.Configure<TrackingViewModel, TodoTrackingPage>();

        PageService.Configure<NoteViewModel, NotePage>();
        PageService.Configure<NoteDetailsViewModel, NoteView>();
        PageService.Configure<NoteDataGridListViewModel, NoteDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<NoteModel, NoteEntity>, NoteDataGridListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<NoteModel,
                NoteEntity>, NoteView>();

        PageService.Configure<ShortcutViewModel, ShortcutPage>();
        PageService.Configure<ShortcutDetailsViewModel, ShortcutView>();
        PageService.Configure<ShortcutDataGridListViewModel, ShortcutDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ShortcutModel, ShortcutEntity>, ShortcutDataGridListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<
                ShortcutModel, ShortcutEntity>, ShortcutView>();

        PageService.Configure<NotificationViewModel, NotificationPage>();
        PageService.Configure<NotificationDetailsViewModel, NotificationView>();
        PageService.Configure<NotificationGridListViewModel, NotificationListView>();
        PageService.Configure<NotificationDataGridListViewModel, NotificationDataGridListView>();
        PageService
            .Configure<GenericDataGridViewModel<NotificationModel, NotificationEntity>, NotificationDataGridListView>();
        PageService.Configure<GenericListViewModel<NotificationModel, NotificationEntity>, NotificationListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<
                NotificationModel, NotificationEntity>, NotificationView>();

        PageService.Configure<WalletViewModel, WalletPage>();
        PageService.Configure<WalletDetailsViewModel, WalletView>();
        PageService.Configure<WalletGridListViewModel, WalletListView>();
        PageService.Configure<WalletDataGridListViewModel, WalletDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<WalletModel, WalletEntity>, WalletDataGridListView>();
        PageService.Configure<GenericListViewModel<WalletModel, WalletEntity>, WalletListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<WalletModel,
                WalletEntity>, WalletView>();

        PageService.Configure<ProcessViewModel, ProcessPage>();
        PageService.Configure<ProcessDetailsViewModel, ProcessView>();
        PageService.Configure<ProcessDataGridListViewModel, ProcessDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ProcessModel, ProcessEntity>, ProcessDataGridListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<ProcessModel
                , ProcessEntity>, ProcessView>();

        PageService.Configure<DashboardViewModel, DashboardPage>();

        PageService.Configure<TodosDashboardViewModel, TodosDashboardPage>();
        PageService.Configure<FinancesDashboardViewModel, FinancesDashboardPage>();
        //PageService.Configure<NotesDashboardViewModel, NotesDashboardPage>();

        PageService.Configure<ApplogDataGridListViewModel, AppLogsPage>();
        PageService.Configure<AppLogsViewModel, AppLogsPage>();
        //Configure<ApplogListViewModel, ApplogListView>();
        //PageService.Configure<GenericDataGridViewModel<ApplogModel, ApplogEntity>, ApplogDataGridListView>();
        //Configure<GenericListViewModel<ApplogModel, ApplogEntity>, ApplogListView>();
        PageService
            .Configure<Application.Common.CommonViewModels.GenericDetailsViewModels.GenericDetailsViewModel<ApplogModel,
                ApplogEntity>, AppLogsPage>();

        PageService.Configure<SettingsViewModel, SettingsPage>();
        PageService.Configure<GeneralSettingsViewModel, GeneralSettingsPage>();
        PageService.Configure<DatabaseSettingsViewModel, DatabaseSettingsPage>();
        PageService.Configure<BackupSettingsViewModel, BackupSettingsPage>();
        PageService.Configure<LoginSettingsViewModel, LoginSettingsPage>();
        PageService.Configure<MinimalSettingsViewModel, MinimalWelcome>();

        PageService.Configure<MainTabsHolderViewModel, MainTabHolderPage>();
        PageService.Configure<AuxTabsHolderViewModel, AuxTabHolderPage>();

        PageService.Configure<ObservableObject, EmptyPage>();
    }
}