using CommunityToolkit.Mvvm.ComponentModel;
using FinanceFlyoutViewModel = DailyTracker.MVVM.Finances.ViewModels.Flyout.FinanceFlyoutViewModel;

namespace DailyTracker.Views;

public sealed partial class FinancesFlyoutContent : Grid
{
    public FinancesFlyoutContent()
    {
        DataContext = Ioc.Default.GetService<FinanceFlyoutViewModel>();
        Loaded += OnLoading;
        InitializeComponent();
    }

    private void OnLoading(object? sender, object args)
    {
        //Unloaded += OnUnloaded;
        Loaded -= OnLoading;

        ViewModel?.Setup();
    }

    private async void OnUnloaded(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is not null)
        {
            await ViewModel.Unload();
        }

        Loaded += OnLoading;
        Unloaded -= OnUnloaded;
    }

    public FinanceFlyoutViewModel? ViewModel => DataContext as FinanceFlyoutViewModel;
}