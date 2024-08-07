using DailyTracker.Application.Finances.ViewModels.FinanceListViewModel;

namespace DailyTracker.Views;

public sealed partial class FinanceDataGridList : UserControl
{
    public FinanceDataGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public FinanceDataGridListViewModel ViewModel
    {
        get => (FinanceDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(FinanceDataGridListViewModel), typeof(FinanceDataGridList), new PropertyMetadata(null));
    #endregion

}
