// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

using DailyTracker.Application.Todos.ViewModels.TodoListViewModel;

namespace DailyTracker.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class TodoGridList : UserControl
{
    public TodoGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public TodoGridListViewModel ViewModel
    {
        get => (TodoGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(TodoGridListViewModel), typeof(TodoGridList), new PropertyMetadata(null));
    #endregion

}
