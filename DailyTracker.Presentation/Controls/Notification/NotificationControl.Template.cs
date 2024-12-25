using Avalonia.Controls.Shapes;

namespace DailyTracker.Controls;

public sealed partial class NotificationControl
{
    private ContentControl notificationControl;
    private Grid mainGrid;
    private Rectangle animationRectangle;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Initialize(e);
    }

    private void Initialize(TemplateAppliedEventArgs e)
    {
        mainGrid = e.NameScope.Find("mainGrid") as Grid;
        notificationControl = e.NameScope.Find("notificationControl") as ContentControl;
        animationRectangle = e.NameScope.Find<Rectangle>("animationRectangle");
    }

    #region Loaded & Unloaded

    [RelayCommand]
    private void OnContainerLoaded()
    {
        mainGrid.PropertyChanged += OnVisiblityChanged;
        notificationControl.PointerEntered += OnPointerEntered;
        notificationControl.PointerExited += OnPointedExited;
    }

    [RelayCommand]
    private void OnContainerUnloaded()
    {
        NotificationManager.StopTimer();

        mainGrid.PropertyChanged -= OnVisiblityChanged;
        notificationControl.PointerEntered -= OnPointerEntered;
        notificationControl.PointerExited -= OnPointedExited;
    }

    #endregion

    private void OnVisiblityChanged(object sender, AvaloniaPropertyChangedEventArgs dp)
    {
        if (!mainGrid.IsVisible)
        {
            return;
        }

        NotificationManager.ShowNext();
    }

    private void OnPointedExited(object sender, PointerEventArgs e)
    {
        NotificationManager.ResumeTimer();
    }

    private void OnPointerEntered(object sender, PointerEventArgs e)
    {
        NotificationManager.PauseTimer();
    }

    private ICommand? _buttonClickedCommand;
    public ICommand ButtonClickedCommand => _buttonClickedCommand ??= new RelayCommand(CloseNotification);
}