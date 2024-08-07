// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

using DailyTracker.Application.Todos.ViewModels.TodoListViewModel;

namespace DailyTracker.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class TodoDataGridList : UserControl
{
    public TodoDataGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public TodoDataGridListViewModel ViewModel
    {
        get => (TodoDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(TodoDataGridListViewModel), typeof(TodoDataGridList), new PropertyMetadata(null));
    #endregion

}
