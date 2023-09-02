namespace DailyTracker.Application.ViewModels;

public interface IDetailToolbarHandler : INotifyPropertyChanged
{
    public bool IsAutoFillEnabled { get; set; }
    public bool IsItemSelected { get; }
    public bool IsEditMode { get; }
    public bool IsValid { get; }
    public BaseModel Entity { get; }
    public IAsyncRelayCommand OpenInNewWindowCommand { get; }
    public IAsyncRelayCommand ShowErrorsCommand { get; }
    public IAsyncRelayCommand AddCommand { get; }
    public IAsyncRelayCommand SaveCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }
    public IAsyncRelayCommand ResetCommand { get; }
    public IAsyncRelayCommand CancelCommand { get; }
    public IRelayCommand EditCommand { get; }
}