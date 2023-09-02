using System.Collections;

namespace DailyTracker.Application.ViewModels;

public abstract partial class ListViewModelBase : ViewModelBase
{
    public ListViewModelBase(ICommonServices commonServices)
        : base(commonServices)
    {
        Load();
    }

    public abstract string ViewName { get; protected set; }
    public abstract string Title { get; }

    [ObservableProperty]
    private object filter;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectionCommand))]
    private object _selectedItem = default;

    //2 properties because of ambigous match when using "Binding" instead of x:Bind
    protected abstract DomainEntityFilterBase ListFilterImpl { get; }
    public DomainEntityFilterBase ListFilter => ListFilterImpl;

    public abstract IEnumerable Items { get; protected set; }

    public CommonGenericListArgs ViewModelArgs { get; protected set; }

    public override CommonGenericListArgs CreateArgs()
    {
        return new CommonGenericListArgs
        {
            Filter = Filter
        };
    }

    public abstract Func<string, Task<IEnumerable<object>>> GridDistinctForFieldGetter { get; }

    protected abstract Task RefreshImpl(CancellationToken cancellationToken = default);

    [RelayCommand]
    protected abstract void OnNavigateToItem(object _item);
    public bool CanNavigateToItem { get; protected set; } = true;

    [RelayCommand]
    protected abstract void OnNavigateToGrid();
    public bool CanNavigateToGrid { get; protected set; } = true;

    [RelayCommand]
    protected abstract void OnNavigateToDataGrid();
    public bool CanNavigateToDataGrid { get; protected set; } = true;

    [RelayCommand]
    protected abstract Task OnOpenItemInNewWindow(object item, CancellationToken cancellationToken = default);

    [RelayCommand]
    protected abstract void OnOpenItemInNewTab(object item);

    [RelayCommand]
    protected abstract void OnNavigateToCharting();
    public bool CanNavigateToCharting { get; protected set; } = true;

    [RelayCommand]
    protected abstract Task OnSubmitFilter(CancellationToken cancellationToken = default);

    [RelayCommand]
    protected void OnSelectionChanged()
    {
        DeleteSelectionCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(CanDeleteSelection), IncludeCancelCommand = true)]
    protected abstract Task OnDeleteSelection(IList<object> _selectedItems, CancellationToken token = default);

    protected bool CanDeleteSelection(IList<object> selectedItems)
    {
        return selectedItems.SafeCount() > 0;
    }
}
