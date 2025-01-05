using System.Threading.Tasks;
using Avalonia.Styling;
using DailyTracker.Application.Common.Services.SettingService;
using DailyTracker.Application.Common.Services.ThemeSelectorService;
using DailyTracker.Base.Application.Services.Activation;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Base.Application.Services.SettingService;
using DailyTracker.TestDesktop;

namespace DailyTracker.Application.Services;

public sealed class ThemeSelectorService : IThemeSelectorService
{
    private readonly ILocalSettingsService _localSettingsService;
    private readonly IDispatcherService _dispatcherService;
    private readonly IStartupControl _startupControl;

    public ThemeSelectorService(ILocalSettingsService localSettingsService, IStartupControl startupControl, IDispatcherService dispatcherService)
    {
        _localSettingsService = localSettingsService;
        _startupControl = startupControl;
        _dispatcherService = dispatcherService;
    }

    public async ValueTask SetThemeAsync(ElementTheme theme)
    {
        await SetRequestedThemeAsync().ConfigureAwait(false);
        await SaveThemeInSettingsAsync(theme).ConfigureAwait(false);
    }

    public async ValueTask SetRequestedThemeAsync()
    {
        var _theme = await LoadThemeFromSettingsAsync().ConfigureAwait(false);

        await _dispatcherService.InvokeAsync(() =>
        {
            if (_startupControl is App _app)
            {
                _app.RequestedThemeVariant = GetElementTheme(_theme);
            }
        }).ConfigureAwait(false);
    }

    private ValueTask<ElementTheme> LoadThemeFromSettingsAsync()
    {
        return ValueTask.FromResult(_localSettingsService.AppTheme);
    }

    private ValueTask SaveThemeInSettingsAsync(ElementTheme theme)
    {
        _localSettingsService.AppTheme = theme;
        return ValueTask.CompletedTask;
    }

    private static ThemeVariant GetElementTheme(ElementTheme _theme) => _theme switch
    {
        ElementTheme.Default => ThemeVariant.Default,
        ElementTheme.Dark => ThemeVariant.Dark,
        ElementTheme.Light => ThemeVariant.Light,
        _ => ThemeVariant.Default
    };
}
