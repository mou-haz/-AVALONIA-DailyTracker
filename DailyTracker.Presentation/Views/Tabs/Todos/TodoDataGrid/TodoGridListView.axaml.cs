using DailyTracker.Application.Todos.ViewModels.TodoListViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoGridListView : Page, IPageWithViewModel
{
    public TodoGridListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public TodoGridListViewModel ViewModel
    {
        get => (TodoGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoGridListViewModel), typeof(TodoGridListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        ViewModel ??= Ioc.Default.GetService<TodoGridListViewModel>();
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        ViewModel.Unload();
    }

    public object PageViewModel => ViewModel;
}
