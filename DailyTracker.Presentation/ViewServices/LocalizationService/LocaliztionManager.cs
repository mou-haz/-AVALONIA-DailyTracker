using DailyTracker.Presentation.Assets;

namespace DailyTracker;

public sealed class LocalizationManager : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private static readonly Lazy<LocalizationManager> _instance = new(() => new LocalizationManager());

    private LocalizationManager() => Resources.Culture = CultureInfo.CurrentUICulture;

    public static LocalizationManager Instance => _instance.Value;

    public object this[string resourceKey] => Resources.ResourceManager.GetString(resourceKey, Resources.Culture) ?? string.Empty;

    public void SetCulture(CultureInfo culture)
    {
        Resources.Culture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;

        OnPropertyChanged(new PropertyChangedEventArgs(string.Empty));
    }

    private void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        PropertyChanged?.Invoke(this, e);
    }
}