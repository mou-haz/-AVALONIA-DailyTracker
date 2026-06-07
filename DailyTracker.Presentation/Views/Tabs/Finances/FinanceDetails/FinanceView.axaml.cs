using DailyTracker.Domain.Entities.Finances;
using DailyTracker.MVVM.Finances.Models.Finance;
using DailyTracker.MVVM.Finances.Models.Product;
using DailyTracker.MVVM.Finances.ViewModels.Details;

namespace DailyTracker.Views;

public sealed partial class FinanceView : DetailsPageWithAuxillarySupport<FinanceModel, FinanceEntity>
{
    public AvaloniaOnlyOneExpandingChecker ExpanderChecker { get; } = new();
    public FinanceView()
    {
        InitializeComponent();
        
        Resources["ProductsGridState"] = new SubItemsContainerWithExpanderStateHolder()
        {
            ExpanderChecker = ExpanderChecker
        };
    }

    public static FuncValueConverter<ProductStates, Brush> StateToBrushConverter = new(
        state => state switch
        {
            ProductStates.Expensive => new SolidColorBrush(Colors.Red),
            ProductStates.ReasonableHigh => new SolidColorBrush(Colors.HotPink),
            ProductStates.ReasonableLow => new SolidColorBrush(Colors.ForestGreen),
            ProductStates.Cheap => new SolidColorBrush(Colors.DarkGreen),
            ProductStates.New => new SolidColorBrush(Colors.Transparent),
            _ => new SolidColorBrush(Colors.Gray)
        });
}