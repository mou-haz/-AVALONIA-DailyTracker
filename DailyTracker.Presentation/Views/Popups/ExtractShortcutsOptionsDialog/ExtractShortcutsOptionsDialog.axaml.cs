using DailyTracker.Application.Services.FilePicker;
using DailyTracker.Application.Shortcut.ExtractShortcuts;

namespace DailyTracker.Views;

public sealed partial class ExtractShortcutsOptionsDialog : StackPanel
{
    private IFileFolderPickerService  fileFolderPickerService;
    public ExtractShortcutsOptionsDialog()
    {
        fileFolderPickerService = Ioc.Default.GetService<IFileFolderPickerService>();
        InitializeComponent();
    }

    public static readonly StyledProperty<ExtractShortcutsRequestDetails> DataProperty =
        AvaloniaProperty.Register<ExtractShortcutsOptionsDialog, ExtractShortcutsRequestDetails>(
            nameof(Data));

    public ExtractShortcutsRequestDetails Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    private async void ChoosePath(object sender, RoutedEventArgs e)
    {
        var path = await fileFolderPickerService.PickFolderAsync();
        PathBox.Text = path?.Path;
    }
}