namespace DailyTracker.Base.Application;

public enum NavigationItemType
{
    NavigationItem,
    Separator
}

public readonly struct IconSource
{
    public string PathData { get; } = null;
    public int? Glyph { get; } = null;
    public Uri? UriSource { get; } = null;
    
    public IconSource(int _glyph)
    {
        Glyph = _glyph;
    }
    
    public IconSource(Uri _uriPath)
    {
        UriSource = _uriPath;
    }

    public IconSource(string _pathData)
    {
        PathData = _pathData;
    }
}

public sealed partial record class NavigationItem(
    Type ViewModel,
    string Label,
    NavigationItemType NavigationItemType = NavigationItemType.NavigationItem,
    IEnumerable<NavigationItem> NavigationItems = null,
    object NavigationParameter = null) : INotifyPropertyChanged
{
    public static NavigationItem SeparatorNavigationItem => new(null,"",NavigationItemType.Separator);

    public event PropertyChangedEventHandler PropertyChanged;

    public IconSource IconSource { get; init; }

    public bool HasBadge => Badge > 0;

    private int badge;
    public int Badge
    {
        get => badge;
        set
        {
            if (badge == value)
            {
                return;
            }

            badge = value;
            PropertyChanged?.Invoke(null, new PropertyChangedEventArgs(nameof(Badge)));
            PropertyChanged?.Invoke(null, new PropertyChangedEventArgs(nameof(HasBadge)));
        }
    }

    public void UpdateBadge(int badgeText)
    {
            Badge = badgeText;
    }

#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    public bool Equals(NavigationItem? navigationItem)
#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    {
        return navigationItem is null
            ? false
            : ViewModel == navigationItem.ViewModel
               && Label == navigationItem.Label
               && NavigationItemType == navigationItem.NavigationItemType
               && NavigationItems == navigationItem.NavigationItems
               && (NavigationParameter?.Equals(navigationItem.NavigationParameter) ?? navigationItem?.NavigationParameter is null);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            ViewModel,
            Label,
            NavigationItemType,
            NavigationParameter);
    }
}