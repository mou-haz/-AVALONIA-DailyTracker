using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModels;
using DailyTracker.Application.Common.CommonViewModels.GenericDetailsViewModels;
using DailyTracker.Base.Application.DerivedModels.ViewWrapper;
using DailyTracker.Base.Domain.Entities.BaseAuditableEntity;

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

    private static GenericAuxillaryViewModel<TModel, TEntity> auxillaryViewModel;

    async Task<GenericAuxillaryViewModel<TModel, TEntity>> GetViewModelAsync()
    {
        if (auxillaryViewModel is not null)
        {
            return auxillaryViewModel;
        }

        auxillaryViewModel = Ioc.Default.GetService<GenericAuxillaryViewModel<TModel, TEntity>>();
        auxillaryViewModel.UpdateUnitChannelId(PageViewModelImpl.GetCommonMessageChannelId);

        await auxillaryViewModel.LoadAsync();

        return auxillaryViewModel;
    }
}