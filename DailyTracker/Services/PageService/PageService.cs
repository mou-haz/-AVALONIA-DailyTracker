using Avalonia.Controls.Templates;
using CommunityToolkit.Mvvm.ComponentModel;
using DailyTracker.Application.Models;
using DailyTracker.Application.Services.Navigation;
using DailyTracker.Domain;
//using DailyTracker.Presentation.Views;

namespace DailyTracker.Infrastructure.Services;

public sealed class PageService : IPageService, IDataTemplate
{
    private readonly ConcurrentDictionary<Type, Type> _viewModelPagesMap = new();
    public Control Build(object data)
    {
        //if (data is not Type _viewModelType)
        //{
        //    return new TextBlock { Text = "Not View Found For ViewModel: " + data.GetType() };
        //}
        var _viewModelType = data.GetType();
        var _viewType = GetPageType(_viewModelType);
        var _view = Ioc.Default.GetService(_viewType) as Control;

        if (_view is null)
        {
            return new TextBlock { Text = "Not View Found For ViewModel: " + data.GetType() };
        }

        return _view;
    }

    public bool Match(object data) => data is ObservableObject;

    public PageService()
    {
        //Configure<ChartFlyoutViewModelBase, ChartFlyoutPage>();

        Configure<LoginViewModel, LoginView>();
        Configure<WelcomeViewModel, WelcomeView>();
        Configure<PersonalInformationSettingsViewModel, PersonalInformationPage>();

        //Configure<ShellViewModel, ShellView>();
        //Configure<MainShellViewModel, MainShellView>();

        //Configure<TodoViewModel, TodoPage>();
        //Configure<TodoDetailsViewModel, TodoView>();
        //Configure<TodoDataGridListViewModel, TodoDataGridListView>();
        //Configure<TodoGridListViewModel, TodoListView>();
        //Configure<TodoGridListViewModel2, TodoGridListView>();
        //Configure<GenericDataGridViewModel<TodoModel, TodoEntity>, TodoDataGridListView>();
        //Configure<GenericListViewModel<TodoModel, TodoEntity>, TodoListView>();
        //Configure<TodoSchedulerViewModel,TodoTimelineSchedulerPage>();
        ////Configure<GenericListViewModel<TodoModel,TodoEntity>, TodoGridListView>();
        //Configure<GenericDetailsViewModel<TodoModel, TodoEntity>, TodoView>();

        //Configure<NoteViewModel, NotePage>();
        //Configure<NoteDetailsViewModel, NoteView>();
        //Configure<NoteGridListViewModel, NoteListView>();
        //Configure<NoteDataGridListViewModel, NoteDataGridListView>();
        //Configure<GenericDataGridViewModel<NotesModel, NoteEntity>, NoteDataGridListView>();
        //Configure<GenericListViewModel<NotesModel, NoteEntity>, NoteListView>();
        //Configure<GenericDetailsViewModel<NotesModel, NoteEntity>, NoteView>();

        //Configure<FinanceViewModel, FinancePage>();
        //Configure<FinanceDetailsViewModel, FinanceView>();
        //Configure<FinanceGridListViewModel, FinanceListView>();
        //Configure<FinanceDataGridListViewModel, FinanceDataGridListView>();
        //Configure<GenericDataGridViewModel<FinanceModel, FinanceEntity>, FinanceDataGridListView>();
        //Configure<GenericListViewModel<FinanceModel, FinanceEntity>, FinanceListView>();
        //Configure<GenericDetailsViewModel<FinanceModel, FinanceEntity>, FinanceView>();

        //Configure<ShortcutViewModel, ShortcutPage>();
        //Configure<ShortcutDetailsViewModel, ShortcutView>();
        ////Configure<ShortcutGridListViewModel, ShortcutListView>();
        //Configure<ShortcutDataGridListViewModel, ShortcutDataGridListView>();
        //Configure<GenericDataGridViewModel<ShortcutModel, ShortcutEntity>, ShortcutDataGridListView>();
        ////Configure<GenericListViewModel<ShortcutModel, ShortcutEntity>, ShortcutListView>();
        //Configure<GenericDetailsViewModel<ShortcutModel, ShortcutEntity>, ShortcutView>();

        //Configure<NotificationViewModel, NotificationPage>();
        //Configure<NotificationDetailsViewModel, NotificationView>();
        //Configure<NotificationGridListViewModel, NotificationListView>();
        //Configure<NotificationDataGridListViewModel, NotificationDataGridListView>();
        //Configure<GenericDataGridViewModel<NotificationModel, NotificationEntity>, NotificationDataGridListView>();
        //Configure<GenericListViewModel<NotificationModel, NotificationEntity>, NotificationListView>();
        //Configure<GenericDetailsViewModel<NotificationModel, NotificationEntity>, NotificationView>();

        //Configure<WalletViewModel, WalletPage>();
        //Configure<WalletDetailsViewModel, WalletView>();
        //Configure<WalletGridListViewModel, WalletListView>();
        //Configure<WalletDataGridListViewModel, WalletDataGridListView>();
        //Configure<GenericDataGridViewModel<WalletModel, WalletEntity>, WalletDataGridListView>();
        //Configure<GenericListViewModel<WalletModel, WalletEntity>, WalletListView>();
        //Configure<GenericDetailsViewModel<WalletModel, WalletEntity>, WalletView>();

        //Configure<ProcessViewModel, ProcessPage>();
        //Configure<ProcessDetailsViewModel, ProcessView>();
        ////Configure<ProcessGridListViewModel, ProcessListView>();
        //Configure<ProcessDataGridListViewModel, ProcessDataGridListView>();
        //Configure<GenericDataGridViewModel<ProcessModel, ProcessEntity>, ProcessDataGridListView>();
        ////Configure<GenericListViewModel<ProcessModel, ProcessEntity>, ProcessListView>();
        //Configure<GenericDetailsViewModel<ProcessModel, ProcessEntity>, ProcessView>();

        //Configure<DashboardViewModel, DashboardPage>();

        //Configure<TodosDashboardViewModel, TodosDashboardPage>();
        //Configure<FinancesDashboardViewModel, FinancesDashboardPage>();
        //Configure<NotesDashboardViewModel, NotesDashboardPage>();

        //Configure<ApplogDataGridListViewModel, AppLogsPage>();
        //Configure<AppLogsViewModel, AppLogsPage>();
        ////Configure<ApplogListViewModel, ApplogListView>();
        //Configure<GenericDataGridViewModel<ApplogModel, ApplogEntity>, ApplogDataGridListView>();
        ////Configure<GenericListViewModel<ApplogModel, ApplogEntity>, ApplogListView>();
        //Configure<GenericDetailsViewModel<ApplogModel, ApplogEntity>, AppLogsPage>();

        Configure<Application.ViewModels.SettingsViewModel, DailyTracker.Views.SettingsPage>();
        Configure<GeneralSettingsViewModel, GeneralSettingsPage>();
        Configure<DatabaseSettingsViewModel, DatabaseSettingsPage>();
        Configure<LoginSettingsViewModel, LoginSettingsPage>();

        //Configure<MainTabsHolderViewModel, MainTabHolderPage>();
        //Configure<AuxTabsHolderViewModel, AuxTabHolderPage>();
    }

    public Type GetPageType<TViewModel>()
    {
        return GetPageType(typeof(TViewModel));
    }

    public Type GetPageType(string key)
    {
        var _result = _viewModelPagesMap.Where(_ => _.Key.FullName == key).Single().Value;
        if (_result is null)
        {
            throw new InvalidOperationException($"View not registered for ViewModel '{key}'");
        }
        return _result;
    }

    public Type GetPageType(Type viewModelType)
    {
        if (!_viewModelPagesMap.TryGetValue(viewModelType, out var pageType))
        {
            throw new InvalidOperationException($"View not registered for ViewModel '{viewModelType.FullName}'");
        }
        return pageType;
    }

    public Type GetViewModelType(Type pageType)
    {
        var type = _viewModelPagesMap.Where(r => r.Value == pageType).Select(r => r.Key).FirstOrDefault();
        
        return type is null 
            ? throw new InvalidOperationException($"Page not registered for ViewModel '{pageType.FullName}'") 
            : type;
    }

    public Type GetViewModelType(string Key)
    {
        return !_viewModelPagesMap.TryGetValue(Type.GetType(Key), out var pageType)
            ? throw new ArgumentException($"Page not found: {Key}. Did you forget to call PageService.Configure?")
            : pageType;
    }

    private void Configure<TViewModel, TView>()
        where TViewModel : ObservableObject
        where TView : UserControl
    {
        var key = typeof(TViewModel);
        var type = typeof(TView);
        if (!_viewModelPagesMap.TryAdd(key, type))
        {
            throw new InvalidOperationException($"ViewModel already registered '{key.FullName}'");
        }
    }
}
