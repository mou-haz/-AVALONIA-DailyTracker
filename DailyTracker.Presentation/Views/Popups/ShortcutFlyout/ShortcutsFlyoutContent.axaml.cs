using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Shortcut.ViewModels.FlyoutViewModel;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Views;

public sealed partial class ShortcutsFlyoutContent : Grid
{
    public ShortcutsFlyoutContent()
    {
        DataContext = Ioc.Default.GetService<ShortcutFlyoutViewModel>();
        InitializeComponent();

        searchBox.Focus();
    }

    private void OnLoading(object sender, RoutedEventArgs args)
    {
        Loaded -= OnLoading;
        Unloaded += OnUnloaded;

        if (DataContext is ShortcutFlyoutViewModel ViewModel)
        {
            ViewModel.RefreshCommand.TryExecuteAsync();
        }
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        Loaded += OnLoading;
        Unloaded -= OnUnloaded;
    }

    public static FuncMultiValueConverter<object, bool> ShouldShortcutModelTreeViewItemBeVisible => new(
        args =>
        {
            var argArray = args.AsArray();

            if (argArray.Length < 3 || argArray[0] is not string searchText || argArray[1] is not bool ignoreCase ||
                argArray[2] is not ShortcutModel shortcutModel)
            {
                return false;
            }

            return ShouldShortcutItemBeVisible(shortcutModel, searchText, ignoreCase);
        });

    private static bool ShouldShortcutItemBeVisible(ShortcutModel shortcut, string highlightText, bool ignoreCase)
    {
        return shortcut.Name.Contains(highlightText,
                   ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) ||
               shortcut.Shortcuts.Any(childShortcut =>
                   ShouldShortcutItemBeVisible(childShortcut, highlightText, ignoreCase));
    }

    public static FuncMultiValueConverter<object, IList> GetButtonParameter = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();

            if (paramArray.Length < 2 || paramArray[0] is not ShortcutsFlyoutContent control)
            {
                return Array.Empty<object>();
            }

            var selectedItem = paramArray[1];
            return selectedItem switch
            {
                _ when ReferenceEquals(selectedItem, control.mostAccessedPivotItem) =>
                    control.mostAccessedTreeview.SelectedItems,
                _ when ReferenceEquals(selectedItem, control.topNodesPivotItem) =>
                    control.treeView.SelectedItems,
                _ => Array.Empty<object>(),
            };
        });
    
    public static FuncMultiValueConverter<object, ShortcutModel> GetSingleButtonParameter = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();

            if (paramArray.Length < 2 || paramArray[0] is not ShortcutsFlyoutContent control)
            {
                return null;
            }

            var selectedItem = paramArray[1];
            return selectedItem switch
            {
                _ when ReferenceEquals(selectedItem, control.mostAccessedPivotItem) =>
                    control.mostAccessedTreeview.SelectedItem as ShortcutModel,
                _ when ReferenceEquals(selectedItem, control.topNodesPivotItem) =>
                    control.treeView.SelectedItem as ShortcutModel,
                _ => null,
            };
        });
    
    public static FuncValueConverter<object, object> Checker = new(
        parameters =>
        {

            return parameters;
        });
}