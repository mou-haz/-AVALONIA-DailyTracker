namespace DailyTracker.Application.ViewModels;

public abstract partial class BaseEntityDetailsViewModel : ViewModelBase, IDetailToolbarHandler
{
    public BaseEntityDetailsViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }

    public abstract BaseModel Entity { get; }

    public abstract bool IsValid { get; }

    [ObservableProperty]
    private bool _isAutoFillEnabled = true;

    [ObservableProperty]
    private bool _isEditMode = false;

    [ObservableProperty]
    private bool _isItemSelected;

    [RelayCommand]
    protected abstract void OnEdit();

    [RelayCommand]
    protected abstract Task OnReset(CancellationToken cancellationToken = default);

    [RelayCommand]
    protected abstract Task OnCancel(CancellationToken cancellationToken = default);

    [RelayCommand(CanExecute = nameof(CanSaveItem), IncludeCancelCommand = true)]
    protected abstract Task OnAdd(CancellationToken cancellationToken);

    [RelayCommand(CanExecute = nameof(CanSaveItem),IncludeCancelCommand = true)]
    protected abstract Task OnSave(CancellationToken cancellationToken);

    protected abstract bool CanSaveItem();

    [RelayCommand(IncludeCancelCommand = true)]
    protected abstract Task OnDelete(CancellationToken token);

    [RelayCommand]
    protected abstract Task OnShowErrors();
}
