using DailyTracker.Application.Applogs;
using DailyTracker.Application.Applogs.ApplogModel;
using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModel;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.GenericDataGridViewModel;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.GenericGridListViewModel;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;
using DailyTracker.Application.Dashboard;
using DailyTracker.Application.Dashboard.FinancesDashboard.FinanceDashboardUseCases;
using DailyTracker.Application.Dashboard.TodosDashboard;
using DailyTracker.Application.Finances.FinanceModel;
using DailyTracker.Application.Finances.ViewModels;
using DailyTracker.Application.Finances.ViewModels.FinanceDetailsViewModel;
using DailyTracker.Application.Finances.ViewModels.FinanceListViewModel;
using DailyTracker.Application.Login;
using DailyTracker.Application.Settings.ViewModels;
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;
using DailyTracker.Application.ViewHolders.Shell;
using DailyTracker.Application.ViewHolders.Shell.MainShellViewModel;
using DailyTracker.Application.Welcome;
using DailyTracker.Base.Application.UtilityRecords.Navigation.NavigableInterfaces;
using DailyTracker.Base.Application.ViewModels.ChartViewModelBase;
using DailyTracker.Controls;
using DailyTracker.Core.IocModules;
using DailyTracker.Domain;
using DailyTracker.Presentation.Views;
using DryIoc;

namespace DailyTracker.Infrastructure.AutofacModules;

internal sealed class NavigationModule : IModule
{
    public void Load(IRegistrator builder)
    {
        builder.Register<IPageService, PageService>(reuse: Reuse.Singleton);

        builder.Register<INavigationService, NavigationService>(reuse: Reuse.Singleton);
        builder.Register<INavigationInstance, NavigationService>(reuse: Reuse.Transient);

        builder.Register<ShellView>(Reuse.Singleton);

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

        PageService.Configure<TabHolderBaseViewModel, TabHolderPage>(true);

        PageService.Configure<FinanceViewModel, FinancePage>();
        PageService.Configure<FinanceDetailsViewModel, FinanceView>();
        PageService.Configure<FinanceGridListViewModel, FinanceListView>();
        PageService.Configure<FinanceDataGridListViewModel, FinanceDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<FinanceModel, FinanceEntity>, FinanceDataGridListView>();
        PageService.Configure<GenericListViewModel<FinanceModel, FinanceEntity>, FinanceListView>();
        PageService.Configure<GenericDetailsViewModel<FinanceModel, FinanceEntity>, FinanceView>();

        /*
        PageService.Configure<TodoViewModel, TodoPage>();
        PageService.Configure<TodoDetailsViewModel, TodoView>();
        PageService.Configure<TodoDataGridListViewModel, TodoDataGridListView>();
        PageService.Configure<TodoGridListViewModel, TodoListView>();
        PageService.Configure<TodoGridListViewModel2, TodoGridListView>();
        PageService.Configure<GenericDataGridViewModel<TodoModel, TodoEntity>, TodoDataGridListView>();
        PageService.Configure<GenericListViewModel<TodoModel, TodoEntity>, TodoListView>();
        PageService.Configure<TodoSchedulerViewModel, TodoTimelineSchedulerPage>();
        //Configure<GenericListViewModel<TodoModel,TodoEntity>, TodoGridListView>();
        PageService.Configure<GenericDetailsViewModel<TodoModel, TodoEntity>, TodoView>();

        PageService.Configure<NoteViewModel, NotePage>();
        PageService.Configure<NoteDetailsViewModel, NoteView>();
        PageService.Configure<NoteGridListViewModel, NoteListView>();
        PageService.Configure<NoteDataGridListViewModel, NoteDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<NoteModel, NoteEntity>, NoteDataGridListView>();
        PageService.Configure<GenericListViewModel<NoteModel, NoteEntity>, NoteListView>();
        PageService.Configure<GenericDetailsViewModel<NoteModel, NoteEntity>, NoteView>();

        PageService.Configure<ShortcutViewModel, ShortcutPage>();
        PageService.Configure<ShortcutDetailsViewModel, ShortcutView>();
        //Configure<ShortcutGridListViewModel, ShortcutListView>();
        PageService.Configure<ShortcutDataGridListViewModel, ShortcutDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ShortcutModel, ShortcutEntity>, ShortcutDataGridListView>();
        //Configure<GenericListViewModel<ShortcutModel, ShortcutEntity>, ShortcutListView>();
        PageService.Configure<GenericDetailsViewModel<ShortcutModel, ShortcutEntity>, ShortcutView>();

        PageService.Configure<NotificationViewModel, NotificationPage>();
        PageService.Configure<NotificationDetailsViewModel, NotificationView>();
        PageService.Configure<NotificationGridListViewModel, NotificationListView>();
        PageService.Configure<NotificationDataGridListViewModel, NotificationDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<NotificationModel, NotificationEntity>, NotificationDataGridListView>();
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
        //Configure<ProcessGridListViewModel, ProcessListView>();
        PageService.Configure<ProcessDataGridListViewModel, ProcessDataGridListView>();
        PageService.Configure<GenericDataGridViewModel<ProcessModel, ProcessEntity>, ProcessDataGridListView>();
        //Configure<GenericListViewModel<ProcessModel, ProcessEntity>, ProcessListView>();
        PageService.Configure<GenericDetailsViewModel<ProcessModel, ProcessEntity>, ProcessView>();
        */

        PageService.Configure<DashboardViewModel, DashboardPage>();

        //PageService.Configure<OldDashboardViewModel, DashboardPage>();

        PageService.Configure<TodosDashboardViewModel, TodosDashboardPage>();
        PageService.Configure<FinancesDashboardViewModel, FinancesDashboardPage>();
        //PageService.Configure<NotesDashboardViewModel, NotesDashboardPage>();

        PageService.Configure<ApplogDataGridListViewModel, AppLogsPage>();
        PageService.Configure<AppLogsViewModel, AppLogsPage>();
        //Configure<ApplogListViewModel, ApplogListView>();
        PageService.Configure<GenericDataGridViewModel<ApplogModel, ApplogEntity>, ApplogDataGridListView>();
        //Configure<GenericListViewModel<ApplogModel, ApplogEntity>, ApplogListView>();
        PageService.Configure<GenericDetailsViewModel<ApplogModel, ApplogEntity>, AppLogsPage>();

        PageService.Configure<SettingsViewModel, SettingsPage>();
        PageService.Configure<GeneralSettingsViewModel, GeneralSettingsPage>();
        PageService.Configure<DatabaseSettingsViewModel, DatabaseSettingsPage>();
        PageService.Configure<BackupSettingsViewModel, BackupSettingsPage>();
        PageService.Configure<LoginSettingsViewModel, LoginSettingsPage>();

        //PageService.Configure<MainTabsHolderViewModel, MainTabHolderPage>();
        //PageService.Configure<AuxTabsHolderViewModel, AuxTabHolderPage>();

        //PageService.Configure<ObservableObject, EmptyPage>();
    }
}