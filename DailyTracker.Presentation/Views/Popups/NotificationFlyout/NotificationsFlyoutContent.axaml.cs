using DailyTracker.Application.Notifications.ViewModel.FlyoutViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationsFlyoutContent : Grid
{
    public NotificationsFlyoutContent()
    {
        DataContext = Ioc.Default.GetService<NotificationFlyoutViewModel>();
        InitializeComponent();
    }

    private void OnLoading(object sender, RoutedEventArgs args)
    {
        Unloaded += OnUnloaded;
        Loaded -= OnLoading;

        if (DataContext is NotificationFlyoutViewModel viewModel)
        {
            viewModel.Setup();
        }
    }

    private async void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is NotificationFlyoutViewModel viewModel)
        {
            await viewModel.Unload();
        }

        Loaded += OnLoading;
        Unloaded -= OnUnloaded;
    }

    public static FuncMultiValueConverter<object, GridLength> GetMarkButtonGridColumnWidth = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();
            if (paramArray.Length < 2)
            {
                return new GridLength(0);
            }

            var selectedItem = paramArray[0];
            return ReferenceEquals(selectedItem, paramArray[1])
                ? new GridLength(1, GridUnitType.Star)
                : new GridLength(0);
        });

    public static FuncMultiValueConverter<TabItem?, bool> GetMarkSelectionButtonVisibility = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();
            if (paramArray.Length < 2)
            {
                return false;
            }
            
            var selectedItem = paramArray[0];
            
            return ReferenceEquals(selectedItem, paramArray[1]);
        });

    public static FuncMultiValueConverter<TabItem?, bool> GetUpdateWalletButtonVisibility = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();
            if (paramArray.Length < 2)
            {
                return false;
            }
            
            var selectedItem = paramArray[0];
            
            return ReferenceEquals(selectedItem, paramArray[1]);
        });

    public static FuncMultiValueConverter<TabItem?, bool> GetDeleteSelectionButtonVisibility = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();
            if (paramArray.Length < 3)
            {
                return false;
            }
            
            var selectedItem = paramArray[0];
            
            return ReferenceEquals(selectedItem, paramArray[1]) ||
                   ReferenceEquals(selectedItem, paramArray[2]);
        });
    
    public static FuncMultiValueConverter<object, IList<object>> GetDeleteSelectionButtonParameter = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();
            if (paramArray.Length < 5)
            {
                return [];
            }

            object selectedItem = paramArray[0];

            return selectedItem switch
            {
                _ when ReferenceEquals(selectedItem, paramArray[1]) =>
                    paramArray[2] as IList<object>,
                _ when ReferenceEquals(selectedItem, paramArray[3]) =>
                    paramArray[4] as IList<object>,
                _ => [],
            };
        });
}