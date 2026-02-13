using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.Dialog.DialogMessages;

namespace DailyTracker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var titleBar = mainView.titleBar;
        titleBar.Margin = new(titleBar.Margin.Left, titleBar.Margin.Top, 177, titleBar.Margin.Bottom);
    }

    public MainView GetMainView() => mainView;

    private bool _closeConfirmed;
    private bool _closingDialogShown;

    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        if (_closingDialogShown)
        {
            e.Cancel = true;
            return;
        }

        if (_closeConfirmed)
        {
            base.OnClosing(e);
            return;
        }

        e.Cancel = true;
        try
        {
            _closingDialogShown = true;
            var response = await Ioc.Default.GetRequiredService<IDialogService>().ShowMessageAsync(new DialogMessage(
                SharedUI.Strings.Resources.Warning,
                SharedUI.Strings.Resources.AppWillExit,
                SharedUI.Strings.Resources.Ok,
                null,
                SharedUI.Strings.Resources.Cancel,
                null));

            _closingDialogShown = false;
            if (response)
            {
                _closeConfirmed = true;
                Close();
                e.Cancel = false;
                base.OnClosing(e);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[MainWindow] Close Dialog:: {ex.GetExceptionDescription()}");
        }
    }
}