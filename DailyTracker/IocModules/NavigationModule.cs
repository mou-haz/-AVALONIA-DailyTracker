using CommunityToolkit.Mvvm.ComponentModel;
using DailyTracker.Application.Applogs;
using DailyTracker.Base.Application.Services.Navigation;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.Domain.Entities.Applogs;
using DailyTracker.Domain.Entities.Finances;
using DailyTracker.Domain.Entities.Notes;
using DailyTracker.Domain.Entities.Notifications;
using DailyTracker.Domain.Entities.Process;
using DailyTracker.Domain.Entities.Shortcuts;
using DailyTracker.Domain.Entities.Todos;
using DailyTracker.Domain.Entities.Wallet;
using DailyTracker.MVVM.Applogs;
using DailyTracker.MVVM.Applogs.Models;
using DailyTracker.MVVM.Base.Navigation.NavigableInterfaces;
using DailyTracker.MVVM.Base.ViewModels.Base.Shell;
using DailyTracker.MVVM.Base.ViewModels.Chart;
using DailyTracker.MVVM.Base.ViewModels.Details;
using DailyTracker.MVVM.Base.ViewModels.List.DataGrid;
using DailyTracker.MVVM.Base.ViewModels.List.GridList;
using DailyTracker.MVVM.Base.ViewModels.Tabs;
using DailyTracker.MVVM.Finances.ViewModels.Flyout;
using DailyTracker.MVVM.Finances.ViewModels.Home;
using DailyTracker.MVVM.Notes.ViewModels.Home;
using DailyTracker.MVVM.Notes.ViewModels.List;
using DailyTracker.MVVM.Notifications.Models.NotificationModels;
using DailyTracker.MVVM.Notifications.ViewModel.Home;
using DailyTracker.MVVM.Notifications.ViewModels.Details;
using DailyTracker.MVVM.Notifications.ViewModels.Flyout;
using DailyTracker.MVVM.Process.ProcessModels;
using DailyTracker.MVVM.Process.ViewModels.Details;
using DailyTracker.MVVM.Process.ViewModels.Home;
using DailyTracker.MVVM.Process.ViewModels.List;
using DailyTracker.MVVM.Settings.ViewModels.General;
using DailyTracker.MVVM.Shortcut.ViewModels.Flyout;
using DailyTracker.MVVM.Shortcut.ViewModels.Home;
using DailyTracker.MVVM.Shortcut.ViewModels.List;
using DailyTracker.MVVM.Todos.ViewModels.Chart;
using DailyTracker.MVVM.Todos.ViewModels.Home;
using DailyTracker.MVVM.ViewHolders.TabHolders;
using DailyTracker.MVVM.Wallet.Models;
using DailyTracker.MVVM.Wallet.ViewModels.Home;
using DailyTracker.MVVM.Wallet.ViewModels.List;
using DailyTracker.Presentation.Views;
using DryIoc;
using AppLogsViewModel = DailyTracker.MVVM.Applogs.AppLogsViewModel;
using BackupSettingsViewModel = DailyTracker.MVVM.Settings.ViewModels.Backup.BackupSettingsViewModel;
using DashboardViewModel = DailyTracker.MVVM.Dashboard.DashboardViewModel;
using DatabaseSettingsViewModel = DailyTracker.MVVM.Settings.ViewModels.Database.DatabaseSettingsViewModel;
using FinanceDataGridListViewModel = DailyTracker.MVVM.Finances.ViewModels.List.FinanceDataGridListViewModel;
using FinanceDetailsViewModel = DailyTracker.MVVM.Finances.ViewModels.Details.FinanceDetailsViewModel;
using FinanceGridListViewModel = DailyTracker.MVVM.Finances.ViewModels.List.FinanceGridListViewModel;
using FinanceModel = DailyTracker.MVVM.Finances.Models.FinanceModels.FinanceModel;
using LoginSettingsViewModel = DailyTracker.MVVM.Settings.ViewModels.Login.LoginSettingsViewModel;
using LoginViewModel = DailyTracker.MVVM.Login.LoginViewModel;
using MainShellViewModel = DailyTracker.MVVM.ViewHolders.Shell.MainShellViewModel.MainShellViewModel;
using MinimalSettingsViewModel = DailyTracker.MVVM.Welcome.MinimalSettingsViewModel;
using NoteDetailsViewModel = DailyTracker.MVVM.Notes.ViewModels.Details.NoteDetailsViewModel;
using NoteModel = DailyTracker.MVVM.Notes.Models.NoteModel;
using NotificationDataGridListViewModel = DailyTracker.MVVM.Notifications.ViewModels.List.NotificationDataGridListViewModel;
using NotificationGridListViewModel = DailyTracker.MVVM.Notifications.ViewModels.List.NotificationGridListViewModel;
using PersonalInformationSettingsViewModel = DailyTracker.MVVM.Welcome.PersonalInformationSettingsViewModel;
using SettingsViewModel = DailyTracker.MVVM.Settings.ViewModels.HomeViewModel.SettingsViewModel;
using ShortcutDetailsViewModel = DailyTracker.MVVM.Shortcut.ViewModels.Details.ShortcutDetailsViewModel;
using ShortcutModel = DailyTracker.MVVM.Shortcut.Models.ShortcutModels.ShortcutModel;
using TodoDataGridListViewModel = DailyTracker.MVVM.Todos.ViewModels.List.TodoDataGridListViewModel;
using TodoDetailsViewModel = DailyTracker.MVVM.Todos.ViewModels.Details.TodoDetailsViewModel;
using TodoGridListViewModel = DailyTracker.MVVM.Todos.ViewModels.List.TodoGridListViewModel;
using TodoModel = DailyTracker.MVVM.Todos.Models.Todos.TodoModel;
using TodoSchedulerViewModel = DailyTracker.MVVM.Todos.ViewModels.Scheduler.TodoSchedulerViewModel;
using TrackingViewModel = DailyTracker.MVVM.Todos.ViewModels.Tracking.TrackingViewModel;
using WalletDataGridListViewModel = DailyTracker.MVVM.Wallet.ViewModels.List.WalletDataGridListViewModel;
using WalletDetailsViewModel = DailyTracker.MVVM.Wallet.ViewModels.Details.WalletDetailsViewModel;
using WelcomeViewModel = DailyTracker.MVVM.Welcome.WelcomeViewModel;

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
            .Configure<GenericDetailsViewModel<FinanceModel, FinanceEntity>, FinanceView>();
        PageService.Configure<FinanceFlyoutViewModel, FinancesFlyoutContent>();
        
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
            .Configure<GenericDetailsViewModel<TodoModel,
                TodoEntity>, TodoView>();
        PageService.Configure<TodoChartViewModel, ChartFlyoutPage>();
        PageService.Configure<TrackingViewModel, TodoTrackingPage>();

        PageService.Configure<NoteViewModel, NotePage>();
        PageService.Configure<NoteDetailsViewModel, NoteView>();
        PageService.Configure<NoteDataGridListViewModel, NoteDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<NoteModel, NoteEntity>, NoteDataGridListView>();
        PageService
            .Configure<GenericDetailsViewModel<NoteModel,
                NoteEntity>, NoteView>();

        PageService.Configure<ShortcutViewModel, ShortcutPage>();
        PageService.Configure<ShortcutDetailsViewModel, ShortcutView>();
        PageService.Configure<ShortcutDataGridListViewModel, ShortcutDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ShortcutModel, ShortcutEntity>, ShortcutDataGridListView>();
        PageService
            .Configure<GenericDetailsViewModel<
                ShortcutModel, ShortcutEntity>, ShortcutView>();
        PageService.Configure<ShortcutFlyoutViewModel, ShortcutsFlyoutContent>();

        PageService.Configure<NotificationViewModel, NotificationPage>();
        PageService.Configure<NotificationDetailsViewModel, NotificationView>();
        PageService.Configure<NotificationGridListViewModel, NotificationListView>();
        PageService.Configure<NotificationDataGridListViewModel, NotificationDataGridListView>();
        PageService
            .Configure<GenericDataGridViewModel<NotificationModel, NotificationEntity>, NotificationDataGridListView>();
        PageService.Configure<GenericListViewModel<NotificationModel, NotificationEntity>, NotificationListView>();
        PageService
            .Configure<GenericDetailsViewModel<
                NotificationModel, NotificationEntity>, NotificationView>();
        PageService.Configure<NotificationFlyoutViewModel, NotificationsFlyoutContent>();

        PageService.Configure<WalletViewModel, WalletPage>();
        PageService.Configure<WalletDetailsViewModel, WalletView>();
        PageService.Configure<WalletGridListViewModel, WalletListView>();
        PageService.Configure<WalletDataGridListViewModel, WalletDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<WalletModel, WalletEntity>, WalletDataGridListView>();
        PageService.Configure<GenericListViewModel<WalletModel, WalletEntity>, WalletListView>();
        PageService
            .Configure<GenericDetailsViewModel<WalletModel,
                WalletEntity>, WalletView>();

        PageService.Configure<ProcessViewModel, ProcessPage>();
        PageService.Configure<ProcessDetailsViewModel, ProcessView>();
        PageService.Configure<ProcessDataGridListViewModel, ProcessDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ProcessModel, ProcessEntity>, ProcessDataGridListView>();
        PageService
            .Configure<GenericDetailsViewModel<ProcessModel
                , ProcessEntity>, ProcessView>();

        PageService.Configure<DashboardViewModel, DashboardPage>();

        PageService.Configure<ApplogDataGridListViewModel, AppLogsPage>();
        PageService.Configure<AppLogsViewModel, AppLogsPage>();
        //Configure<ApplogListViewModel, ApplogListView>();
        //PageService.Configure<GenericDataGridViewModel<ApplogModel, ApplogEntity>, ApplogDataGridListView>();
        //Configure<GenericListViewModel<ApplogModel, ApplogEntity>, ApplogListView>();
        PageService
            .Configure<GenericDetailsViewModel<ApplogModel,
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