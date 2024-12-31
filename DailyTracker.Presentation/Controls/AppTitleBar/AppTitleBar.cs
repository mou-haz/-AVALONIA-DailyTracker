using System.Numerics;
using Avalonia.Labs.Notifications;
using DailyTracker.Application.TitleBar;
using FluentAvalonia.UI.Windowing;

namespace DailyTracker.Controls;

public partial class AppTitleBar : TemplatedControl
{
    private Popup notificationsFlyoutPopup;
    
    public AppTitleBar()
    {
        WrapWindowAsTitlebar( /*null*/);
        InitializeNotificationManager();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        notificationsFlyoutPopup = e.NameScope.Find<Popup>("PART_NotificationsFlyoutPopup");
    }

    private void InitializeNotificationManager()
    {
        var manager = NativeNotificationManager.Current;
        if (manager != null)
        {
            manager.NotificationCompleted += OnNotificationInvoked;
        }
    }

    private void OnNotificationInvoked(object? sender, NativeNotificationCompletedEventArgs e)
    {
        switch (e.ActionTag)
        {
            case TitlebarViewModel.alertsNotificationsKey:
                Dispatcher.UIThread.InvokeAsync(() => { notificationsFlyoutPopup.IsOpen = true; },
                    DispatcherPriority.Send);
                break;
        }
    }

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
            Ioc.Default.GetService<TitlebarViewModel>());

    #endregion

    public void WrapWindowAsTitlebar( /*AppWindowTitleBar titleBar*/)
    {
        ViewModel.PropertyChanged += WeakViewModelPropertyChangedListener.OnEvent;
    }

    private WeakEventListener<AppTitleBar, object?, PropertyChangedEventArgs>? _weakViewModelPropertyChangedListener;

    private WeakEventListener<AppTitleBar, object?, PropertyChangedEventArgs> WeakViewModelPropertyChangedListener =>
        _weakViewModelPropertyChangedListener ??=
            new(this)
            {
                OnEventAction = (instance, _, args) =>
                {
                    if (args.PropertyName == nameof(TitlebarViewModel.RequiredCount))
                    {
                        UpdateBadgeIcon(instance.ViewModel!.RequiredCount);
                    }
                },
                OnDetachAction = (weakEventListener) => ViewModel.PropertyChanged -= weakEventListener.OnEvent,
            };

    private static void UpdateBadgeIcon(int _newRequiredCount)
    {
        //badge manager ?

        //if (!RuntimeHelper.IsMSIX)
        //{
        //    return;
        //}

        //if (_newRequiredCount > 0)
        //{
        //    var badgeXml = BadgeUpdateManager.GetTemplateContent(BadgeTemplateType.BadgeNumber);
        //    var badgeElement = badgeXml.SelectSingleNode("badge") as XmlElement;

        //    badgeElement.SetAttribute("value", _newRequiredCount.ToString());
        //    var badgeNotification = new BadgeNotification(badgeXml);

        //    BadgeUpdateManager.CreateBadgeUpdaterForApplication().Update(badgeNotification);
        //}
        //else
        //{
        //    BadgeUpdateManager.CreateBadgeUpdaterForApplication().Clear();
        //}
    }

    private void UpdateTitleBar(AppWindowTitleBar WindowTitleBar)
    {
        //TODO: make titlebar transparent

        //WindowTitleBar.BackgroundColor = Colors.Transparent;
        //WindowTitleBar.ForegroundColor = Colors.Transparent;
        //WindowTitleBar.ButtonBackgroundColor = Colors.Transparent;
        //WindowTitleBar.ButtonForegroundColor = Colors.Transparent;
        //WindowTitleBar.IconShowOptions = IconShowOptions.HideIconAndSystemMenu;

        //TitlebarFillerRect.Loaded += (rect, args) => ResetDragRects(WindowTitleBar);
        //TitlebarFillerRect.SizeChanged += (rect, args) => ResetDragRects(WindowTitleBar);
    }

    private void ResetDragRects(AppWindowTitleBar WindowTitleBar)
    {
        var scaleAdjustment = 1.1; /*GetScaleAdjustment();*/
        //title bar will be extended and navigation back button will be at the beggining
        var NavigationBackButtonWidth = 40;

        //AppTitleBar.Margin =
        //    FlowDirection == FlowDirection.LeftToRight
        //    ? new Thickness(WindowTitleBar.LeftInset / scaleAdjustment, 0, WindowTitleBar.RightInset / scaleAdjustment, 0)
        //    : new Thickness(WindowTitleBar.RightInset / scaleAdjustment, 0, WindowTitleBar.LeftInset / scaleAdjustment, 0);

        //WindowTitleBar.SetDragRectangles(new RectInt32[]
        //{
        //    new RectInt32(
        //        (int)((AppTitleBar.Margin.Left + TitleSection.ActualWidth) * scaleAdjustment) + NavigationBackButtonWidth,
        //        0,
        //        (int)(TitlebarFillerRect.ActualWidth * scaleAdjustment) - NavigationBackButtonWidth,
        //        (int)(BarHeight* scaleAdjustment))
        //});
    }

    private void TitlebarFillerRect_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var window = TopLevel.GetTopLevel(this) as Window;
        window?.BeginMoveDrag(e);
    }

    private static readonly SolidColorBrush Warning = new(Colors.Red);
    private static readonly SolidColorBrush Good = new(Colors.Green);
    private static readonly SolidColorBrush Alert = new(Colors.Yellow);
    private static readonly SolidColorBrush AlertWarning = new(Colors.OrangeRed);
    private static readonly SolidColorBrush Information = new(Colors.DarkGray);

    public static FuncValueConverter<NotificationState, Brush> NotificationStateToBackgroundConverter = new(
        value => value switch
        {
            null => Information,
            _ when value.Equals(NotificationState.Good) => Good,
            _ when value.Equals(NotificationState.Warning) => Warning,
            _ when value.Equals(NotificationState.Alert) => Alert,
            _ when value.Equals(NotificationState.WarningAndAlert) => AlertWarning,
            _ => Information
        });

    public static FuncValueConverter<Vector3, double> VectorToXTranslationConverter = new(
        vector3 => vector3.X);
}