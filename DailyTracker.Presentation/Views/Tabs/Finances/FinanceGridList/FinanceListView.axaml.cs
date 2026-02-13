using DailyTracker.Domain.Entities.Finances;
using DailyTracker.MVVM.Finances.Models.Finance;

namespace DailyTracker.Views;

public sealed partial class FinanceListView : GridListPage<FinanceModel, FinanceEntity>
{
    public FinanceListView()
    {
        InitializeComponent();
    }
}