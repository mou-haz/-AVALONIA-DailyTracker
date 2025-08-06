
using Avalonia.Markup.Xaml.Templates;
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;

namespace DailyTracker.Views;

public sealed partial class BackupSettingsPage : UserControl, IPageWithViewModel<BackupSettingsViewModel>
{
    public BackupSettingsPage()
    {
        InitializeComponent();
    }

    public BackupSettingsViewModel PageViewModelImpl => DataContext as BackupSettingsViewModel;

    public Task SetViewModelImpl(BackupSettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }

    public static FuncMultiValueConverter<object, IEnumerable<MenuItem>>
        OptionToItemsConverter = new(args =>
        {
            var argsArray = args.AsArray();

            if (argsArray.Length < 3 || argsArray[0] is not IEnumerable<BackupRestoreHandlerOption> options ||
                argsArray[1] is not ICommand clickCommand || argsArray[2] is not DataTemplate itemTemplate)
            {
                return [];
            }

            return options.Select(option => new MenuItem
            {
                Command = clickCommand,
                CommandParameter = option,
                Header = option.Name,
                Icon = IconSourceGenerator.GenerateIconFromSource(option.Icon)
            });
        });

    public static FuncMultiValueConverter<object, object?>
        FirstItemConverter = new(args =>
        {
            var argsArray = args.AsArray();
            return argsArray.Length < 1 ? null : argsArray[0] as IList<object>;
        });
}