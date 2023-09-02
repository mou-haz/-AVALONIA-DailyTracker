namespace DailyTracker.Application.Services;

public sealed class DefaultLocalSettingsService : ILocalSettingsService
{
    private readonly string _defaultApplicationDataFolder = $"{_appName}/ApplicationData";
    private const string _defaultLocalSettingsFile = "LocalSettings.json";

    private readonly IFileService _fileService;
    private readonly LocalSettingsOptions _options;

    private readonly string _localApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private readonly string _applicationDataFolder;
    private readonly string _localsettingsFile;

    private IDictionary<string, object> _settings;

    private bool _isInitialized;

    public string AppName => _appName;

#if DEBUG
    static readonly string _appName = Assembly.GetExecutingAssembly().GetName().Name + "DEBUG";
#else
    static readonly string _appName = Assembly.GetExecutingAssembly().GetName().Name;
#endif

    public DefaultLocalSettingsService(IFileService fileService)
    {
        _fileService = fileService;
        _options = new LocalSettingsOptions(_defaultApplicationDataFolder, _defaultLocalSettingsFile);

        _applicationDataFolder = Path.Combine(_localApplicationData, _options.ApplicationDataFolder ?? _defaultApplicationDataFolder);
        _localsettingsFile = _options.LocalSettingsFile ?? _defaultLocalSettingsFile;

        _settings = new Dictionary<string, object>();
    }

    private async Task InitializeAsync()
    {
        if (_isInitialized)
        {
            return;
        }

        _settings = await Task.Run(() => _fileService.Read<IDictionary<string, object>>(_applicationDataFolder, _localsettingsFile)) ?? new Dictionary<string, object>();

        _isInitialized = true;
    }

    public async Task<T> ReadSettingAsync<T>(string key, T _default)
    {
        await InitializeAsync();

        if (_settings != null && _settings.TryGetValue(key, out var obj))
        {
            return await Json.ToObjectAsync<T>((string)obj);
        }

        return _default;
    }

    public T ReadSetting<T>(string key, T _default)
    {
        Task.Run(async () =>
        {
            await InitializeAsync();
        }).Wait();

        if (_settings != null && _settings.TryGetValue(key, out var obj))
        {
            return Json.ToObject<T>((string)obj);
        }

        return _default;
    }

    public async Task SaveSettingAsync<T>(string key, T value)
    {
        await InitializeAsync();

        _settings[key] = await Json.StringifyAsync(value);

        await Task.Run(() => _fileService.Save(_applicationDataFolder, _localsettingsFile, _settings));
    }

    public async void SaveSetting<T>(string key, T value)
    {
        await InitializeAsync();

        _settings[key] = Json.Stringify(value);

        _fileService.Save(_applicationDataFolder, _localsettingsFile, _settings);
    }
}
