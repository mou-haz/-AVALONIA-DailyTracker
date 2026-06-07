using DailyTracker.MVVM.Finances.Models.Product;
using DailyTracker.SharedUI;
using DailyTracker.SharedUI.ViewHelpers;

namespace DailyTracker.Views;

public sealed partial class ProductsContainer() : GenericSubItemsContainer<ProductModel>([
    new DefaultSortingOption<ProductModel, ProductSortingOptions>(p => p.Name, new NameLocalizationSource(),
        ProductSortingOptions.Name),
    new DefaultSortingOption<ProductModel, ProductSortingOptions>(p => p.Quantity, new QuantityLocalizationSource(),
        ProductSortingOptions.Quantity),
    new DefaultSortingOption<ProductModel, ProductSortingOptions>(p => p.ProductDue, new DueLocalizationSource(),
        ProductSortingOptions.Due),
    new DefaultSortingOption<ProductModel, ProductSortingOptions>(p => p.ProductPaid, new PaidLocalizationSource(),
        ProductSortingOptions.Paid),
    new DefaultSortingOption<ProductModel, ProductSortingOptions>(p => p.FinalPrice,
        new FinalPriceLocalizationSource(), ProductSortingOptions.FinalPrice),
]);