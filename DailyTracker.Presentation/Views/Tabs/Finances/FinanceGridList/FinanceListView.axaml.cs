using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Domain.Entities.FinanceEntities;

namespace DailyTracker.Views;

public sealed partial class FinanceListView : GridListPage<FinanceModel, FinanceEntity>
{
    public FinanceListView()
    {
        InitializeComponent();
    }
}