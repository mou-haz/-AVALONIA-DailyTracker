namespace DailyTracker.Application.ViewModels;

public partial class ShellViewModel : ViewModelBase,
    INavigatedTo,
    IRecipient<AuthencationUpdatedMessage>,
    IRecipient<StateReportMessage>,
    IRecipient<DisableThisViewMessage>,
    IRecipient<DisableOtherViewsMessage>,
    IRecipient<DisableAllViewsMessage>,
    IRecipient<EnableThisViewMessage>,
    IRecipient<EnableOtherViewsMessage>,
    IRecipient<EnableAllViewsMessage>
{
    protected readonly INavigationInstance _navigationService;
    public ShellViewModel(ICommonServices commonServices, INavigationInstance navigationInstance)
        : base(commonServices)
    {
        _navigationService = navigationInstance;
        //IsLocked = !loginService.IsAuthenticated;
        IsLocked = false;

        Load();
    }

    public override ShellArgs CreateArgs()
    {
        return new ShellArgs(
            _navigationService.GetContentViewModelType,
            _navigationService.GetContentNavigationArgs);
    }

    [ObservableProperty]
    private bool _isLocked = false;

    [ObservableProperty]
    private bool _isEnabled = true;

    [ObservableProperty]
    private string _message = Resources.Ready;

    [ObservableProperty]
    private MessageType _messageType = MessageType.Information;

    [ObservableProperty]
    private bool _isError = false;
    
    protected object _navigationFrame = null;
    
    //public void InitializeNotificationService(object notifier)
    //{
    //    _notificationSerivce.Initialize(notifier);
    //}

    public void InitializeNavigationService(object mainFrame)
    {
        _navigationFrame = mainFrame;
    }

    public async virtual Task LoadAsync(ShellArgs args)
    {
        if (args is not null)
        {
            await DispatcherService.InvokeAsync(() => _navigationService.Navigate(args.ViewModel, args.Parameter));
        }
    }

    public async void Receive(AuthencationUpdatedMessage message)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            IsLocked = !message.Value;
        }).ConfigureAwait(false);
    }

    public async void Receive(StateReportMessage message)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            Message = message.MessageStruct.Message;
            MessageType = message.MessageStruct.Type;
        }).ConfigureAwait(false);
    }

    public async void Receive(DisableThisViewMessage message)
    {
        if (this != message.Sender)
        {
            return;
        }

        await DispatcherService.InvokeAsync(() =>
        {
            Message = message.Message;
            IsEnabled = false;
        }).ConfigureAwait(false);
    }

    public async void Receive(DisableOtherViewsMessage message)
    {
        if (this == message.Sender)
        {
            return;
        }

        await DispatcherService.InvokeAsync(() =>
        {
            Message = message.Message;
            IsEnabled = false;
        }).ConfigureAwait(false);
    }

    public async void Receive(DisableAllViewsMessage message)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            Message = message.Message;
            IsEnabled = false;
        }).ConfigureAwait(false);
    }

    public async void Receive(EnableThisViewMessage message)
    {
        if (this != message.Sender)
        {
            return;
        }

        await DispatcherService.InvokeAsync(() =>
        {
            Message = message.Message;
            IsEnabled = true;
        }).ConfigureAwait(false);
    }

    public async void Receive(EnableOtherViewsMessage message)
    {
        if (this == message.Sender)
        {
            return;
        }

        await DispatcherService.InvokeAsync(() =>
        {
            Message = message.Message;
            IsEnabled = true;
        }).ConfigureAwait(false);
    }

    public async void Receive(EnableAllViewsMessage message)
    {
        await DispatcherService.InvokeAsync(() =>
        {
            Message = message.Message;
            IsEnabled = true;
        }).ConfigureAwait(false);
    }

    public async Task OnNavigatedTo(object parameter)
    {
        if (parameter is not ShellArgs _shellArgs)
        {
            return;
        }

        _navigationService.Initialize(_navigationFrame);
        _navigationFrame = null;

        await LoadAsync(_shellArgs).ConfigureAwait(false);
    }
}