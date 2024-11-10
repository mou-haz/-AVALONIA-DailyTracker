using DailyTracker.Presentation.Strings;

namespace DailyTracker;

public sealed class LocalizationManager : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private static readonly Lazy<LocalizationManager> _instance = new(() => new LocalizationManager());

    private LocalizationManager() => Resources.Culture = CultureInfo.CurrentUICulture;

    public static LocalizationManager Instance => _instance.Value;

    public object this[string resourceKey]
    {
        get
        {
            if (resourceKey == nameof(Resources.EnableAutoFilling))
            {
                
            }

            var result = Resources.ResourceManager.GetString(resourceKey) ?? string.Empty;
            return result;
        }
    }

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