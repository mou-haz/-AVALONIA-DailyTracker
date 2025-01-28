using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Application.Finances.Models.ProductModels;
using DailyTracker.Application.Finances.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.FinanceEntities;

namespace DailyTracker.Views;

public sealed partial class FinanceView : DetailsPageWithAuxillarySupport<FinanceModel, FinanceEntity>
{
    public const string productNameColumnTemplateResourceKey = "NameColumnTemplate";

    public FinanceView()
    {
        InitializeComponent();
    }

    #region CanEdit

    public static readonly StyledProperty<bool> CanEditProducts =
        AvaloniaProperty.Register<FinanceView, bool>(nameof(CanEdit));

    public bool CanEdit
    {
        get => GetValue(CanEditProducts);
        set => SetValue(CanEditProducts, value);
    }

    #endregion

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
                    model => model.Quantity,
                    (model, newValue) => model.Quantity = (int)newValue,
                    width: GridLength.Star,
                    displayFormat: "#"),

                new TemplateColumn<ProductModel>(
                    LocalizationManager.Instance["Name"],
                    productNameColumnTemplateResourceKey,
                    null,
                    width: GridLength.Star),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["ProductDue"],
                    model => model.ProductDue,
                    nameof(ProductModel.ProductDue),
                    width: GridLength.Star,
                    displayFormat: "N2"),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["ProductPaid"],
                    model => model.ProductPaid,
                    nameof(ProductModel.ProductPaid),
                    width: GridLength.Star,
                    displayFormat: "N2"),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["FinalPrice"],
                    model => model.FinalPrice,
                    nameof(ProductModel.FinalPrice),
                    width: GridLength.Star,
                    displayFormat: "N2"),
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