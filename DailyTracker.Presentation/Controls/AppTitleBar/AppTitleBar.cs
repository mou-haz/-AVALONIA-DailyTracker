using System.Numerics;
using Avalonia.Labs.Notifications;
using DailyTracker.Base.Application.Services.Launcher;
using DailyTracker.MVVM.TitleBar;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Controls;

public class AppTitleBar : TemplatedControl
{
    private Popup? _notificationsFlyoutPopup;
    private Popup? _financesFlyoutPopup;

    public AppTitleBar()
    {
        NotificationFlyoutPopupCommand =
            new RelayCommand(() => _notificationsFlyoutPopup?.IsOpen = !_notificationsFlyoutPopup.IsOpen);
        InitializeNotificationManager();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _notificationsFlyoutPopup = e.NameScope.Find<Popup>("PART_NotificationsFlyoutPopup")!;
        _financesFlyoutPopup = e.NameScope.Find<Popup>("PART_FinancesFlyoutPopup")!;
    }

    private void InitializeNotificationManager()
    {
        NativeNotificationManager.Current?.NotificationCompleted += OnNotificationInvoked;
    }

    private async void OnNotificationInvoked(object? sender, NativeNotificationCompletedEventArgs e)
    {
        switch (e.ActionTag)
        {
            case TitlebarViewModel.AlertsNotificationsKey:
                var uriService = Ioc.Default.GetRequiredService<IUriLauncher>();
                await uriService.BringSelfToFront(CancellationToken.None).ConfigureAwait(false);
                if (_notificationsFlyoutPopup is not null)
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { _notificationsFlyoutPopup.IsOpen = true; },
                        DispatcherPriority.Send);
                }

                break;
            case TitlebarViewModel.FinanceAlertsKey:
                if (_financesFlyoutPopup is not null)
                {
                    await Dispatcher.UIThread.InvokeAsync(() => { _financesFlyoutPopup.IsOpen = true; },
                        DispatcherPriority.Send);
                }

                break;
        }
    }

    public ICommand NotificationFlyoutPopupCommand { get; }
    
    #region BarHeight

    public int BarHeight
    {
        get => GetValue(BarHeightProperty);
        set => SetValue(BarHeightProperty, value);
    }

    public static readonly StyledProperty<int> BarHeightProperty =
        AvaloniaProperty.Register<AppTitleBar, int>(nameof(BarHeight), 48);

    #endregion

    #region AppTitleText

    public string AppTitleText
    {
        get => GetValue(AppTitleTextProperty);
        set => SetValue(AppTitleTextProperty, value);
    }

    public static readonly StyledProperty<string> AppTitleTextProperty =
        AvaloniaProperty.Register<AppTitleBar, string>(nameof(AppTitleText), string.Empty);

    #endregion

    #region ViewModel

    public TitlebarViewModel ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly StyledProperty<TitlebarViewModel> ViewModelProperty =
        AvaloniaProperty.Register<AppTitleBar, TitlebarViewModel>(nameof(ViewModel),
            Ioc.Default.GetService<TitlebarViewModel>()!);

    #endregion

    private static readonly SolidColorBrush Warning = new(Colors.Red);
    private static readonly SolidColorBrush Good = new(Colors.Green);
    private static readonly SolidColorBrush Alert = new(Colors.Yellow);
    private static readonly SolidColorBrush AlertWarning = new(Colors.OrangeRed);
    private static readonly SolidColorBrush Information = new(Colors.DarkGray);

    public static FuncValueConverter<NotificationState, Brush> NotificationStateToBackgroundConverter = new(value =>
        value switch
        {
            null => Information,
            _ when value.Equals(NotificationState.Good) => Good,
            _ when value.Equals(NotificationState.Warning) => Warning,
            _ when value.Equals(NotificationState.Alert) => Alert,
            _ when value.Equals(NotificationState.WarningAndAlert) => AlertWarning,
            _ => Information
        });

    public static FuncMultiValueConverter<object, double> VectorToXTranslationConverter =
        new(args => args is not [Vector3 vector3, false] ? 5 : vector3.X);
}