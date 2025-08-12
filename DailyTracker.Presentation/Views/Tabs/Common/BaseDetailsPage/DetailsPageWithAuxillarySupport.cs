using DailyTracker.Base.Domain.Entities.BaseAuditableEntity;
using DailyTracker.MVVM.Base.DerivedModels.ViewWrapper;
using DailyTracker.MVVM.Base.ViewModels.Details;
using DailyTracker.MVVM.Base.ViewModels.QuickInfo;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public partial class DetailsPageWithAuxillarySupport<TModel, TEntity> : GenericDetailsPage,
    IPageWithViewModel<GenericDetailsViewModel<TModel, TEntity>>
    where TEntity : class, IBaseAuditableEntity, new()
    where TModel : BaseEntityViewWrapper<TEntity>, new()
{
    public GenericDetailsViewModel<TModel, TEntity> PageViewModelImpl =>
        DataContext as GenericDetailsViewModel<TModel, TEntity>;

    public Task SetViewModelImpl(GenericDetailsViewModel<TModel, TEntity> viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
    
    [RelayCommand]
    private void ShowAuxillary(object source) => OnShowAuxillary(source, new());
    
    public async void OnShowAuxillary(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            auxillaryFlyout ??= new Flyout()
            {
                Content = new AuxillaryPanel()
                {
                    ViewModel = await GetViewModelAsync()
                },
                Placement = PlacementMode.LeftEdgeAlignedTop,
            };

            auxillaryFlyout.ShowAt(button, false);
        }
    }

    private Flyout auxillaryFlyout = null;

    private static GenericQuickInfoViewModel<TModel, TEntity> auxillaryViewModel;

    async Task<GenericQuickInfoViewModel<TModel, TEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericQuickInfoViewModel<TModel, TEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(PageViewModelImpl.GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}