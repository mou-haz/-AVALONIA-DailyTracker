using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Finances.FinanceModel;
using DailyTracker.Application.Finances.Models.ProductModel;
using DailyTracker.Application.Finances.ViewModels.FinanceDetailsViewModel;
using DailyTracker.Domain;
using DevExpress.WinUI.Grid;

namespace DailyTracker.Views;

public sealed partial class FinanceDetails : UserControl
{
    public FinanceDetails()
    {
        InitializeComponent();
    }

    #region ViewModel
    public FinanceDetailsViewModel ViewModel
    {
        get => (FinanceDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(FinanceDetailsViewModel), typeof(FinanceDetails), new PropertyMetadata(null));
    #endregion

    public async void OnShowAuxillary(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement button)
        {
            auxillaryFlyout ??= new Flyout()
            {
                Content = new AuxillayPanel()
                {
                    ViewModel = await GetViewModelAsync()
                }
            };

            auxillaryFlyout.ShowAt(button, new FlyoutShowOptions()
            {
                Placement = FlyoutPlacementMode.LeftEdgeAlignedTop,
            });
        }
    }

    private Flyout auxillaryFlyout = null;

    private static GenericAuxillaryViewModel<FinanceModel, FinanceEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<FinanceModel, FinanceEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<FinanceModel, FinanceEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(ViewModel.GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }

    private void OnCustomCellAppearance(object sender, CustomCellAppearanceEventArgs e)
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
    }

    private void OnProductNameChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (sender.ItemsSource is IList<string> source && source.Contains(sender.Text))
        {

        }
    }
}