using Avalonia.Interactivity;
using DailyTracker.Application.ViewHolders.TitleBar;
using DailyTracker.Base.Application.UtilityRecords;
using FluentAvalonia.UI.Windowing;

namespace DailyTracker.Controls;
public partial class TitleBar : UserControl
{
    public TitleBar()
    {
        InitializeComponent();
        WrapWindowAsTitlebar(null);
    }

    #region BarHeight
    public int BarHeight
    {
        get => GetValue(BarHeightProperty);
        set => SetValue(BarHeightProperty, value);
    }
    public static readonly StyledProperty<int> BarHeightProperty = AvaloniaProperty.Register<TitleBar, int>(nameof(BarHeight), 48);
    #endregion

    #region AppTitleText
    public string AppTitleText
    {
        get => GetValue(AppTitleTextProperty);
        set => SetValue(AppTitleTextProperty, value);
    }
    public static readonly StyledProperty<string> AppTitleTextProperty = AvaloniaProperty.Register<TitleBar, string>(nameof(AppTitleText), string.Empty);
    #endregion

    private TitlebarViewModel ViewModel => DataContext as TitlebarViewModel;

    public void WrapWindowAsTitlebar(AppWindowTitleBar titleBar)
    {
        DataContext ??= Ioc.Default.GetService<TitlebarViewModel>();

        var _weakListener = new WeakEventListener<TitleBar, object, PropertyChangedEventArgs>(this)
        {
            OnEventAction = (_, _, args) =>
            {
                if (args.PropertyName == nameof(TitlebarViewModel.RequiredCount))
                {
                    UpdateBadgeIcon(ViewModel.RequiredCount);
                }
            },
            OnDetachAction = (weakEventListener) => ViewModel.PropertyChanged -= weakEventListener.OnEvent,
        };

        ViewModel.PropertyChanged += _weakListener.OnEvent;
        
        UpdateTitleBar(titleBar);
    }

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

    private void NotificationsButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        button.Flyout?.Hide();

        button.Flyout = new Flyout()
        {
            ShowMode = FlyoutShowMode.Standard,
            //Content = new NotificationsFlyout()
        };

        button.Flyout.ShowAt(button);
    }

    private void ShortcutButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        button.Flyout?.Hide();

        button.Flyout = new Flyout()
        {
            ShowMode = FlyoutShowMode.Standard,
            //Content = new ShortcutsFlyout()
        };

        button.Flyout.ShowAt(button);
    }

    //#region Dpi related
    ////https://learn.microsoft.com/en-us/windows/apps/develop/title-bar?tabs=wasdk
    //[DllImport("Shcore.dll", SetLastError = true)]
    //internal static extern int GetDpiForMonitor(IntPtr hmonitor, Monitor_DPI_Type dpiType, out uint dpiX, out uint dpiY);

    //internal enum Monitor_DPI_Type : int
    //{
    //    MDT_Effective_DPI = 0,
    //    MDT_Angular_DPI = 1,
    //    MDT_Raw_DPI = 2,
    //    MDT_Default = MDT_Effective_DPI
    //}

    //private double GetScaleAdjustment()
    //{
    //    //var hWnd = Ioc.Default.GetService<IWindowHandleService>().GetWindowHandle();
    //    //var wndId = Win32Interop.GetWindowIdFromWindow(hWnd);
    //    //var displayArea = DisplayArea.GetFromWindowId(wndId, DisplayAreaFallback.Primary);
    //    //var hMonitor = Win32Interop.GetMonitorFromDisplayId(displayArea.DisplayId);

    //    //// Get DPI.
    //    //var result = GetDpiForMonitor(hMonitor, Monitor_DPI_Type.MDT_Default, out var dpiX, out var _);
    //    //if (result != 0)
    //    //{
    //    //    throw new Exception("Could not get DPI for monitor.");
    //    //}

    //    //var scaleFactorPercent = (uint)(((long)dpiX * 100 + (96 >> 1)) / 96);
    //    //return scaleFactorPercent / 100.0;
    //    return 1.1;
    //}
    //#endregion
}