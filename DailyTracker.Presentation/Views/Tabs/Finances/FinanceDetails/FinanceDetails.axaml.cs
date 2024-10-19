using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Templates;
using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Application.Finances.Models.ProductModels;
using DailyTracker.Application.Finances.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.FinanceEntity;

namespace DailyTracker.Views;

public sealed partial class FinanceDetails : UserControl
{
    public FinanceDetails()
    {
        InitializeComponent();
    }

    #region CanEdit

    public static readonly StyledProperty<bool> CanEditProducts =
        AvaloniaProperty.Register<FinanceDetails, bool>(nameof(CanEdit));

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

                new AutoCompleteColumn<ProductModel>(
                    LocalizationManager.Instance["Name"],
                    model => model.Name,
                    nameof(ProductModel.Name),
                    viewModel.SuggestionSource,
                    (model , newName) => model.Name = newName,
                    width: GridLength.Star),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["ProductDue"],
                    model => model.ProductDue,
                    (model, newValue) => model.ProductDue = newValue,
                    width: GridLength.Star,
                    displayFormat: "#.##"),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["ProductPaid"],
                    model => model.ProductPaid,
                    (model, newValue) => model.ProductPaid = newValue,
                    width: GridLength.Star,
                    displayFormat: "#.##"),

                new NumericColumn<ProductModel>(
                    LocalizationManager.Instance["FinalPrice"],
                    model => model.FinalPrice,
                    (model, newValue) => model.FinalPrice = newValue,
                    width: GridLength.Star,
                    displayFormat: "#.##"),
            ]);

            return result;
        });

    public async void OnShowAuxillary(object sender, RoutedEventArgs e)
    {
        if (sender is not Control button)
        {
            return;
        }

        _auxillaryFlyout ??= new Flyout()
        {
            Content = new AuxillaryPanel()
            {
                ViewModel = await GetViewModelAsync()
            }
        };

        _auxillaryFlyout.ShowAt(button, true);
    }

    private Flyout? _auxillaryFlyout = null;

    private static GenericAuxillaryViewModel<FinanceModel, FinanceEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<FinanceModel, FinanceEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<FinanceModel, FinanceEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(((FinanceDetailsViewModel)DataContext).GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }

    public static FuncValueConverter<ProductStates, Brush> StateToBrushConverter = new(
        state => state switch
        {
            ProductStates.Expensive => new SolidColorBrush(Colors.Red),
            ProductStates.ReasonableHigh => new SolidColorBrush(Colors.HotPink),
            ProductStates.ReasonableLow => new SolidColorBrush(Colors.Yellow),
            ProductStates.Cheap => new SolidColorBrush(Colors.Green),
            ProductStates.New => new SolidColorBrush(Colors.Transparent),
            _ => new SolidColorBrush(Colors.Gray)
        });
}