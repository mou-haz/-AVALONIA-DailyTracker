using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Application.Shortcut.ViewModels.FlyoutViewModel;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Views;

public sealed partial class ShortcutsFlyoutContent : Grid
{
    // public static readonly StyledProperty<string> SearchTermProperty =
    //     AvaloniaProperty.Register<ShortcutsFlyoutContent, string>(
    //         nameof(SearchTerm));
    //
    // public string SearchTerm
    // {
    //     get => GetValue(SearchTermProperty);
    //     set => SetValue(SearchTermProperty, value);
    // }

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

            if (argArray.Length < 4 || argArray[0] is not string searchText || argArray[1] is not bool ignoreCase ||
                argArray[2] is not string shortcutModelName || argArray[3] is not IEnumerable<ShortcutModel> children)
            {
                return true;
            }

            return string.IsNullOrWhiteSpace(searchText) ||
                   ShouldShortcutItemBeVisible(shortcutModelName, children, searchText, ignoreCase);
        });

    private static bool ShouldShortcutItemBeVisible(string name, IEnumerable<ShortcutModel> shortcuts,
        string highlightText, bool ignoreCase)
    {
        return name.Contains(highlightText,
                   ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) ||
               shortcuts.Any(childShortcut =>
                   ShouldShortcutItemBeVisible(childShortcut.Name, childShortcut.Shortcuts, highlightText, ignoreCase));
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

public partial class ShortcutModelTreeDecoy : AvaloniaObject
{
    public static readonly StyledProperty<bool> HasHiddenProperty =
        AvaloniaProperty.Register<ShortcutModelTreeDecoy, bool>(
            nameof(HasHidden));

    public bool HasHidden
    {
        get => GetValue(HasHiddenProperty);
        set => SetValue(HasHiddenProperty, value);
    }

    public static readonly StyledProperty<ICollection<ShortcutModel>> ChildrenProperty =
        AvaloniaProperty.Register<ShortcutModelTreeDecoy, ICollection<ShortcutModel>>(
            nameof(Children));

    public ICollection<ShortcutModel> Children
    {
        get => GetValue(ChildrenProperty);
        set => SetValue(ChildrenProperty, value);
    }

    public static readonly DirectProperty<ShortcutModelTreeDecoy, ICollection<ShortcutModel>> ActualChildrenProperty =
        AvaloniaProperty.RegisterDirect<ShortcutModelTreeDecoy, ICollection<ShortcutModel>>(
            nameof(ActualChildren),
            (owner) => owner.ActualChildren);

    private ICollection<ShortcutModel> _actualChildren;

    public ICollection<ShortcutModel> ActualChildren
    {
        get => _actualChildren;
        set => SetAndRaise(ActualChildrenProperty, ref _actualChildren, value);
    }
}