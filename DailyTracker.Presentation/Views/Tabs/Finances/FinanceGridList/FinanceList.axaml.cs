using DailyTracker.Application.Finances.ViewModels.FinanceListViewModel;

namespace DailyTracker.Views;

public sealed partial class FinanceList : UserControl
{
    public FinanceList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public FinanceGridListViewModel ViewModel
    {
        get => (FinanceGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(FinanceGridListViewModel), typeof(FinanceList), new PropertyMetadata(null));
    #endregion

}
