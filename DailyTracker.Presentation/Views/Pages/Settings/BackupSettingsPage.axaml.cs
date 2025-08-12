using DailyTracker.MVVM.Settings.ViewModels.Backup;
using DailyTracker.MVVM.Settings.ViewModels.Backup.Options;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class BackupSettingsPage : UserControl, IPageWithViewModel<BackupSettingsViewModel>
{
    public BackupSettingsPage()
    {
        InitializeComponent();
    }
    
    #region IsMini

    public bool IsMini
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            if (value)
            {
                UpdateToMiniLayout();
            }
            else
            {
                UpdateToNormalLayout();
            }
        }
    }

    #endregion

    private void UpdateToMiniLayout()
    {
        Grid.SetColumn(backupButton, 0);
        Grid.SetColumn(syncButton, 0);
        Grid.SetColumn(restoreButton, 0);
        Grid.SetColumn(commandsPanel, 0);
        
        buttonsGrid.ColumnDefinitions = ColumnDefinitions.Parse("*");
        buttonsGrid.RowDefinitions = RowDefinitions.Parse("*,5,*,5,*,5,*");
        
        Grid.SetRow(commandsPanel, 0);
        Grid.SetRow(backupButton, 2);
        Grid.SetRow(syncButton, 4);
        Grid.SetRow(restoreButton, 6);
    }

    private void UpdateToNormalLayout()
    {
        Grid.SetRow(backupButton, 0);
        Grid.SetRow(syncButton, 0);
        Grid.SetRow(restoreButton, 0);
        Grid.SetRow(commandsPanel, 0);
        
        buttonsGrid.RowDefinitions = RowDefinitions.Parse("*");
        buttonsGrid.ColumnDefinitions = ColumnDefinitions.Parse("2*,*,2*,*,2*,*,Auto");
        
        Grid.SetColumn(backupButton, 0);
        Grid.SetColumn(syncButton, 2);
        Grid.SetColumn(restoreButton, 4);
        Grid.SetColumn(commandsPanel, 6);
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

    public static FuncMultiValueConverter<object, SolidColorBrush>
        GetValidationBackground = new(args =>
        {
            var argsArray = args.AsArray();
            if (argsArray.Length < 6 || argsArray[2] is not SolidColorBrush success ||
                argsArray[3] is not SolidColorBrush failure || argsArray[4] is not SolidColorBrush caution ||
                argsArray[5] is not SolidColorBrush background)
            {
                return new SolidColorBrush(Colors.Transparent);
            }

            if (argsArray[0] is null && argsArray[1] is null)
            {
                return background;
            }

            if (argsArray[0] is true ^ argsArray[1] is true)
            {
                return caution;
            }

            if (argsArray[0] is true && argsArray[1] is true)
            {
                return success;
            }

            return failure;
        });

    private const double MiniLimit = 450;

    private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        IsMini = buttonsGrid.Bounds.Width <= MiniLimit;
    }
}