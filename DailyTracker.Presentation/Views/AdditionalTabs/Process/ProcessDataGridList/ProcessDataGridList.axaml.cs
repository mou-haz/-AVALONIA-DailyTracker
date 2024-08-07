using DailyTracker.Application.Process.ViewModel.ProcessListViewModel;

namespace DailyTracker.Views;

public sealed partial class ProcessDataGridList : UserControl
{
    public ProcessDataGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public ProcessDataGridListViewModel ViewModel
    {
        get => (ProcessDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(ProcessDataGridListViewModel), typeof(ProcessDataGridList), new PropertyMetadata(null));
    #endregion

}
