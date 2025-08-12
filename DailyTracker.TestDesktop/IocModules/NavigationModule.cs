using System;
using DailyTracker.Application.Applogs;
using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModels;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.GenericDataGridViewModel;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.GenericGridListViewModel;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;
using DailyTracker.Application.Dashboard;
using DailyTracker.Application.Dashboard.TodosDashboard;
using DailyTracker.Application.Login;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Application.Notes.ViewModels.DetailsViewModel;
using DailyTracker.Application.Notifications.ViewModel.ListViewModels;
using DailyTracker.Application.Services;
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Shortcut.ViewModels.DetailsViewModel;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;
using DailyTracker.Application.Todos.ViewModels.ListViewModels;
using DailyTracker.Application.Todos.ViewModels.TrackingViewModel;
using DailyTracker.Application.ViewHolders.Shell.MainShellViewModel;
using DailyTracker.Application.Wallet.ViewModels.DetailsViewModel;
using DailyTracker.Application.Wallet.ViewModels.ListViewModels;
using DailyTracker.Application.Welcome;
using DailyTracker.Base.Application.Services.Activation;
using DailyTracker.Base.Application.Services.Navigation;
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
using DailyTracker.Infrastructure.Services;
using DailyTracker.MVVM.Applogs;
using DailyTracker.MVVM.Applogs.Models;
using DailyTracker.MVVM.Base.Navigation.NavigableInterfaces;
using DailyTracker.MVVM.Base.ViewModels.Base.Shell;
using DailyTracker.MVVM.Base.ViewModels.Chart;
using DailyTracker.MVVM.Base.ViewModels.ChartViewModelBase;
using DailyTracker.MVVM.Base.ViewModels.Details;
using DailyTracker.MVVM.Base.ViewModels.List.DataGrid;
using DailyTracker.MVVM.Base.ViewModels.List.GridList;
using DailyTracker.MVVM.Base.ViewModels.Tabs;
using DailyTracker.MVVM.Dashboard;
using DailyTracker.MVVM.Dashboard.TodosDashboard;
using DailyTracker.MVVM.Finances.ViewModels.Home;
using DailyTracker.MVVM.Login;
using DailyTracker.MVVM.Notes.Models;
using DailyTracker.MVVM.Notes.ViewModels.Details;
using DailyTracker.MVVM.Notes.ViewModels.Home;
using DailyTracker.MVVM.Notes.ViewModels.List;
using DailyTracker.MVVM.Notifications.Models.NotificationModels;
using DailyTracker.MVVM.Notifications.ViewModel.Details;
using DailyTracker.MVVM.Notifications.ViewModel.Home;
using DailyTracker.MVVM.Notifications.ViewModel.List;
using DailyTracker.MVVM.Notifications.ViewModels.List;
using DailyTracker.MVVM.Process.ProcessModels;
using DailyTracker.MVVM.Process.ViewModels.Details;
using DailyTracker.MVVM.Process.ViewModels.Home;
using DailyTracker.MVVM.Process.ViewModels.List;
using DailyTracker.MVVM.Settings.ViewModels.Backup;
using DailyTracker.MVVM.Settings.ViewModels.Database;
using DailyTracker.MVVM.Settings.ViewModels.General;
using DailyTracker.MVVM.Shortcut.Models.ShortcutModels;
using DailyTracker.MVVM.Shortcut.ViewModels.Details;
using DailyTracker.MVVM.Shortcut.ViewModels.Home;
using DailyTracker.MVVM.Shortcut.ViewModels.List;
using DailyTracker.MVVM.Todos.Models.TodoModels;
using DailyTracker.MVVM.Todos.ViewModels.Chart;
using DailyTracker.MVVM.Todos.ViewModels.Details;
using DailyTracker.MVVM.Todos.ViewModels.Home;
using DailyTracker.MVVM.Todos.ViewModels.List;
using DailyTracker.MVVM.Todos.ViewModels.Tracking;
using DailyTracker.MVVM.ViewHolders.Shell.MainShellViewModel;
using DailyTracker.MVVM.ViewHolders.TabHolders;
using DailyTracker.MVVM.Wallet.Models;
using DailyTracker.MVVM.Wallet.ViewModels.Details;
using DailyTracker.MVVM.Wallet.ViewModels.Home;
using DailyTracker.MVVM.Wallet.ViewModels.List;
using DailyTracker.MVVM.Welcome;
using DailyTracker.Presentation.Views;
using DailyTracker.Views;
using DryIoc;
using FinanceDataGridListViewModel = DailyTracker.MVVM.Finances.ViewModels.List.FinanceDataGridListViewModel;
using FinanceDetailsViewModel = DailyTracker.MVVM.Finances.ViewModels.Details.FinanceDetailsViewModel;
using FinanceGridListViewModel = DailyTracker.MVVM.Finances.ViewModels.List.FinanceGridListViewModel;
using FinanceModel = DailyTracker.MVVM.Finances.Models.FinanceModels.FinanceModel;
using FinancesDashboardViewModel = DailyTracker.MVVM.Dashboard.FinancesDashboard.FinancesDashboardViewModel;
using LoginSettingsViewModel = DailyTracker.MVVM.Settings.ViewModels.Login.LoginSettingsViewModel;
using SettingsViewModel = DailyTracker.MVVM.Settings.ViewModels.HomeViewModel.SettingsViewModel;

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
        //Configure<WelcomeViewModel, WelcomeView>();
        PageService.Configure<WelcomeViewModel, WelcomeView>();
        PageService.Configure<PersonalInformationSettingsViewModel, PersonalInformationPage>();

        PageService.Configure<ShellViewModel, ShellView>();
        PageService.Configure<MainShellViewModel, MainShellView>();

        //PageService.Configure<TabHolderBaseViewModel, TabHolderPage>(true);

        PageService.Configure<FinanceViewModel, FinancePage>();
        PageService.Configure<FinanceDetailsViewModel, FinanceView>();
        PageService.Configure<FinanceGridListViewModel, FinanceListView>();
        PageService.Configure<FinanceDataGridListViewModel, FinanceDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<FinanceModel, FinanceEntity>, FinanceDataGridListView>();
        PageService.Configure<GenericListViewModel<FinanceModel, FinanceEntity>, FinanceListView>();
        PageService.Configure<GenericDetailsViewModel<FinanceModel, FinanceEntity>, FinanceView>();


        PageService.Configure<TodoViewModel, TodoPage>();
        PageService.Configure<TodoDetailsViewModel, TodoView>();
        PageService.Configure<TodoDataGridListViewModel, TodoDataGridListView>();
        PageService.Configure<TodoGridListViewModel, TodoListView>();
        //PageService.Configure<TodoGridListViewModel2, TodoGridListView>();
        PageService.Configure<GenericDataGridViewModel<TodoModel, TodoEntity>, TodoDataGridListView>();
        PageService.Configure<GenericListViewModel<TodoModel, TodoEntity>, TodoListView>();
        //PageService.Configure<TodoSchedulerViewModel, TodoTimelineSchedulerPage>();
        //Configure<GenericListViewModel<TodoModel,TodoEntity>, TodoGridListView>();
        PageService.Configure<GenericDetailsViewModel<TodoModel, TodoEntity>, TodoView>();
        PageService.Configure<TodoChartViewModel, ChartFlyoutPage>();
        PageService.Configure<TrackingViewModel, TodoTrackingPage>();

        PageService.Configure<NoteViewModel, NotePage>();
        PageService.Configure<NoteDetailsViewModel, NoteView>();
        PageService.Configure<NoteDataGridListViewModel, NoteDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<NoteModel, NoteEntity>, NoteDataGridListView>();
        PageService.Configure<GenericDetailsViewModel<NoteModel, NoteEntity>, NoteView>();


        PageService.Configure<ShortcutViewModel, ShortcutPage>();
        PageService.Configure<ShortcutDetailsViewModel, ShortcutView>();
        PageService.Configure<ShortcutDataGridListViewModel, ShortcutDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ShortcutModel, ShortcutEntity>, ShortcutDataGridListView>();
        PageService.Configure<GenericDetailsViewModel<ShortcutModel, ShortcutEntity>, ShortcutView>();

        PageService.Configure<NotificationViewModel, NotificationPage>();
        PageService.Configure<NotificationDetailsViewModel, NotificationView>();
        PageService.Configure<NotificationGridListViewModel, NotificationListView>();
        PageService.Configure<NotificationDataGridListViewModel, NotificationDataGridListView>();
        PageService
            .Configure<GenericDataGridViewModel<NotificationModel, NotificationEntity>, NotificationDataGridListView>();
        PageService.Configure<GenericListViewModel<NotificationModel, NotificationEntity>, NotificationListView>();
        PageService.Configure<GenericDetailsViewModel<NotificationModel, NotificationEntity>, NotificationView>();

        PageService.Configure<WalletViewModel, WalletPage>();
        PageService.Configure<WalletDetailsViewModel, WalletView>();
        PageService.Configure<WalletGridListViewModel, WalletListView>();
        PageService.Configure<WalletDataGridListViewModel, WalletDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<WalletModel, WalletEntity>, WalletDataGridListView>();
        PageService.Configure<GenericListViewModel<WalletModel, WalletEntity>, WalletListView>();
        PageService.Configure<GenericDetailsViewModel<WalletModel, WalletEntity>, WalletView>();

        PageService.Configure<ProcessViewModel, ProcessPage>();
        PageService.Configure<ProcessDetailsViewModel, ProcessView>();
        PageService.Configure<ProcessDataGridListViewModel, ProcessDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ProcessModel, ProcessEntity>, ProcessDataGridListView>();
        PageService.Configure<GenericDetailsViewModel<ProcessModel, ProcessEntity>, ProcessView>();

        PageService.Configure<DashboardViewModel, DashboardPage>();

        PageService.Configure<TodosDashboardViewModel, TodosDashboardPage>();
        PageService.Configure<FinancesDashboardViewModel, FinancesDashboardPage>();
        //PageService.Configure<NotesDashboardViewModel, NotesDashboardPage>();

        PageService.Configure<ApplogDataGridListViewModel, AppLogsPage>();
        PageService.Configure<AppLogsViewModel, AppLogsPage>();
        //Configure<ApplogListViewModel, ApplogListView>();
        //PageService.Configure<GenericDataGridViewModel<ApplogModel, ApplogEntity>, ApplogDataGridListView>();
        //Configure<GenericListViewModel<ApplogModel, ApplogEntity>, ApplogListView>();
        PageService.Configure<GenericDetailsViewModel<ApplogModel, ApplogEntity>, AppLogsPage>();

        PageService.Configure<SettingsViewModel, SettingsPage>();
        PageService.Configure<GeneralSettingsViewModel, GeneralSettingsPage>();
        PageService.Configure<DatabaseSettingsViewModel, DatabaseSettingsPage>();
        PageService.Configure<BackupSettingsViewModel, BackupSettingsPage>();
        PageService.Configure<LoginSettingsViewModel, LoginSettingsPage>();

        PageService.Configure<MainTabsHolderViewModel, MainTabHolderPage>();
        PageService.Configure<AuxTabsHolderViewModel, AuxTabHolderPage>();

        //PageService.Configure<ObservableObject, EmptyPage>();
    }
}