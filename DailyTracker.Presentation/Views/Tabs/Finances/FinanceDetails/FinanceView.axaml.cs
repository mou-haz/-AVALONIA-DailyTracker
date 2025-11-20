using DailyTracker.Domain.Entities.Finances;
using DailyTracker.MVVM.Finances.Models.FinanceModels;
using DailyTracker.MVVM.Finances.Models.ProductModels;
using DailyTracker.MVVM.Finances.ViewModels.Details;

namespace DailyTracker.Views;

public sealed partial class FinanceView : DetailsPageWithAuxillarySupport<FinanceModel, FinanceEntity>
{
    public const string productNameColumnTemplateResourceKey = "NameColumnTemplate";

    public FinanceView()
    {
        InitializeComponent();
    }

    private static FuncMultiValueConverter<object, FlatTreeDataGridSource<ProductModel>>?
        _observableProductsToTreeListConverter;

    public static FuncMultiValueConverter<object, FlatTreeDataGridSource<ProductModel>>
        ObservableProductsToTreeListConverter => _observableProductsToTreeListConverter ??=
        new(parameters =>
        {
            var parametersArray = parameters.AsArray();
            if (parametersArray.Length < 2 || parametersArray[0] is not FinanceDetailsViewModel viewModel ||
                parametersArray[1] is not IEnumerable<ProductModel> source)
            {
                return null;
            }

            var result = new FlatTreeDataGridSource<ProductModel>(source);

            result.Columns.AddRange(
            [
                new IndicatorColumn<ProductModel>(model => model),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["Quantity"],
                    model => (double)model.Quantity,
                    nameof(ProductModel.Quantity),
                    width: GridLength.Star,
                    displayFormat: "0.##"),

                new TemplateColumn<ProductModel>(
                    LocalizationManager.Instance["Name"],
                    productNameColumnTemplateResourceKey,
                    null,
                    width: GridLength.Star),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["ProductDue"],
                    model => (double)model.ProductDue,
                    nameof(ProductModel.ProductDue),
                    width: GridLength.Star,
                    displayFormat: "0.##"),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["ProductPaid"],
                    model =>(double) model.ProductPaid,
                    nameof(ProductModel.ProductPaid),
                    width: GridLength.Star,
                    displayFormat: "0.##"),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["FinalPrice"],
                    model =>(double) model.FinalPrice,
                    nameof(ProductModel.FinalPrice),
                    width: GridLength.Star,
                    displayFormat: "0.##"),
            ]);

            return result;
        });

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