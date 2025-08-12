using DailyTracker.Base.Domain.Entities.BaseAuditableEntity;
using DailyTracker.MVVM.Base.DerivedModels.ViewWrapper;
using DailyTracker.MVVM.Base.ViewModels.List.GridList;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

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