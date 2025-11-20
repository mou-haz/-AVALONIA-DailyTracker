using System.Buffers;
using DailyTracker.MVVM.Base.SummaryItems;
using DailyTracker.MVVM.Shortcut.Models.ShortcutModels;
using DailyTracker.MVVM.Shortcut.ViewModels.Flyout;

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
        //Unloaded += OnUnloaded;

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
                argArray[2] is not ITreeSummaryItem treeItem)
            {
                return true;
            }

            return string.IsNullOrWhiteSpace(searchText) ||
                   ShouldShortcutItemBeVisible(treeItem, searchText, ignoreCase);
        });

    private static bool ShouldShortcutItemBeVisible(ITreeSummaryItem root,
        string highlightText, bool ignoreCase)
    {
        var searchValue = SearchValues.Create([highlightText], ignoreCase
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal);

        return GetRecursiveSummaryItemText(root).Any(name => name.ContainsAny(searchValue));
    }

    private static IEnumerable<string> GetRecursiveSummaryItemText(ITreeSummaryItem item)
    {
        yield return item.Text;
        var subItems = item.SubItems?.OfType<ITreeSummaryItem>().SelectMany(GetRecursiveSummaryItemText);

        if (subItems is null)
        {
            yield break;
        }
        
        foreach (var subItem in subItems)
        {
            yield return subItem;
        }
    }
    
    public static FuncMultiValueConverter<object, IList<object>> GetButtonParameter = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();
            if (paramArray.Length < 5)
            {
                return [];
            }

            object selectedItem = paramArray[0];

            return selectedItem switch
            {
                _ when ReferenceEquals(selectedItem, paramArray[1]) =>
                    paramArray[2] as IList<object>,
                _ when ReferenceEquals(selectedItem, paramArray[3]) =>
                    paramArray[4] as IList<object>,
                _ => [],
            };
        });

    public static FuncMultiValueConverter<object, ShortcutModel> GetSingleButtonParameter = new(
        parameters =>
        {
            var paramArray = parameters.AsArray();
            if (paramArray.Length < 5)
            {
                return null;
            }

            object selectedItem = paramArray[0];

            return selectedItem switch
            {
                _ when ReferenceEquals(selectedItem, paramArray[1]) =>
                    paramArray[2] as ShortcutModel,
                _ when ReferenceEquals(selectedItem, paramArray[3]) =>
                    paramArray[4] as ShortcutModel,
                _ => null,
            };
        });
}