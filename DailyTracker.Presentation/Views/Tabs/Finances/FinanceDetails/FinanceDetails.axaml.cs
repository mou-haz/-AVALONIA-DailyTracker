using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Finances.FinanceModel;
using DailyTracker.Application.Finances.Models.ProductModel;
using DailyTracker.Application.Finances.ViewModels.FinanceDetailsViewModel;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Application.UtilityRecords;
using DailyTracker.Domain;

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
    
    #region EditableItemProducts
    public static readonly StyledProperty<FlatTreeDataGridSource<ProductModelWrapper>> EditableItemProductsProperty =
        AvaloniaProperty.Register<FinanceDetails, FlatTreeDataGridSource<ProductModelWrapper>>(nameof(EditableItemProducts));

    public FlatTreeDataGridSource<ProductModelWrapper> EditableItemProducts
    {
        get => GetValue(EditableItemProductsProperty);
        set => SetValue(EditableItemProductsProperty, value);
    }
    #endregion

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        
        var weakLoadedListener = new WeakEventListener<FinanceDetails, object, PropertyChangedEventArgs>(this)
        {
            OnEventAction = (instance, sender, args) =>
            {
                if (args.PropertyName != nameof(FinanceDetailsViewModel.EditableItemProducts))
                {
                    return;
                }

                EditableItemProducts =
                    new FlatTreeDataGridSource<ProductModelWrapper>(((FinanceDetailsViewModel)DataContext)
                        .EditableItemProducts);

                EditableItemProducts.Columns.AddRange(
                [
                    new TemplateColumn<ProductModelWrapper>(
                        LocalizationManager.Instance["Product"],
                        "NameColumn"),

                    new TemplateColumn<ProductModelWrapper>(
                        LocalizationManager.Instance["ProductsDue"],
                        "ProductDueColumn"),

                    new TemplateColumn<ProductModelWrapper>(
                        LocalizationManager.Instance["ProductPaid"],
                        "ProductPaidColumn"),
                ]);
                
            },

            OnDetachAction = (listener) => ((FinanceDetailsViewModel)DataContext).PropertyChanged -= listener.OnEvent
        };

        if (DataContext is FinanceDetailsViewModel viewModel)
        {
            viewModel.PropertyChanged += weakLoadedListener.OnEvent;
        }
    }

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

        _auxillaryFlyout.ShowAt(button, true /*new FlyoutShowOptions()
            {
                Placement = FlyoutPlacementMode.LeftEdgeAlignedTop,
            }*/);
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

    /*private void OnCustomCellAppearance(object sender, CustomCellAppearanceEventArgs e)
    {
        if (sender is not GridControl gridControl || gridControl.GetRow(e.RowHandle) is not ProductModelWrapper product)
        {
            return;
        }

        (SolidColorBrush newBackground, SolidColorBrush newRowBackground) = product.ProductState switch
        {
            ProductStates.Expensive => (new SolidColorBrush(Colors.Red), new SolidColorBrush(Colors.PaleVioletRed)),
            ProductStates.ReasonableHigh => (new SolidColorBrush(Colors.Pink), new SolidColorBrush(Colors.Transparent)),
            ProductStates.ReasonableLow => (new SolidColorBrush(Colors.Green), new SolidColorBrush(Colors.Transparent)),
            ProductStates.Cheap => (new SolidColorBrush(Colors.Green), new SolidColorBrush(Colors.Transparent)),
            ProductStates.New => (new SolidColorBrush(Colors.Gray), new SolidColorBrush(Colors.Gray)),
            _ => (new SolidColorBrush(Colors.Gray), new SolidColorBrush(Colors.Gray)),
        };

        if (!e.IsRowSelected)
        {
            e.ResultFormat.Background = newBackground;
        }

        if (e.RowConditionalFormat is not null)
        {
            e.RowConditionalFormat.Background = newRowBackground;
        }
    }*/
}

public sealed class ProductModelColumn : TemplateColumn<ProductModelWrapper>
{
    public ProductModelColumn(object? header, IDataTemplate cellTemplate, IDataTemplate? cellEditingTemplate = null, GridLength? width = null, TemplateColumnOptions<ProductModelWrapper>? options = null) 
        : base(header, cellTemplate, cellEditingTemplate, width, options)
    {
    }

    public ProductModelColumn(object? header, object cellTemplateResourceKey, object? cellEditingTemplateResourceKey = null, GridLength? width = null, TemplateColumnOptions<ProductModelWrapper>? options = null)
        : base(header, cellTemplateResourceKey, cellEditingTemplateResourceKey, width, options)
    {
    }
}