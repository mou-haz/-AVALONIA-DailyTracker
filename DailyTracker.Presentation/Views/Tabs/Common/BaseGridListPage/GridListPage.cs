using DailyTracker.Application.Common.CommonViewModels.ListViewModels.GenericGridListViewModel;
using DailyTracker.Base.Application.DerivedModels.ViewWrapper;
using DailyTracker.Base.Domain.Entities.BaseAuditableEntity;

namespace DailyTracker.Views;

public class GridListPage<TModel, TEntity> : BaseGridListPage,
    IPageWithViewModel<GenericListViewModel<TModel, TEntity>>
    where TEntity : class, IBaseAuditableEntity, new()
    where TModel : BaseEntityViewWrapper<TEntity>, new()
{
    public GenericListViewModel<TModel, TEntity> PageViewModelImpl =>
        DataContext as GenericListViewModel<TModel, TEntity>;

    public Task SetViewModelImpl(GenericListViewModel<TModel, TEntity> viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}