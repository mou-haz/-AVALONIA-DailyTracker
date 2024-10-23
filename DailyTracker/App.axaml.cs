using System.IO;
using System.Runtime.InteropServices;
using Avalonia;
using CommunityToolkit.Mvvm.Messaging;
using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Services.Activation;
using DailyTracker.Application.Common.Services.SettingService;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Core.IocModules;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.IocModules;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MinimalMediator.Helpers;
using Serilog;
using SkiaSharp;

namespace DailyTracker;

public partial class App : Avalonia.Application, IStartupControl
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        LiveCharts.Configure(config =>
                config
                    // you can override the theme 
                    .AddDarkTheme()
                    //.HasGlobalSKTypeface(SKTypeface.FromFamilyName("Noto"))
                    .HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('أ'))
            // In case you need a non-Latin based font, you must register a typeface for SkiaSharp
            //.HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('汉')) // <- Chinese 
            //.HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('あ')) // <- Japanese 
            //.HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('헬')) // <- Korean 
            //.HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('Ж'))  // <- Russian 

            //.HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('أ'))  // <- Arabic 
            //.UseRightToLeftSettings() // Enables right to left tooltips 

            // finally register your own mappers
            // you can learn more about mappers at:
            // https://livecharts.dev/docs/avalonia/2.0.0-rc2/Overview.Mappers

            // here we use the index as X, and the population as Y 
            //.HasMap<City>((city, index) => new(index, city.Population)) 
            // .HasMap<Foo>( .... ) 
            // .HasMap<Bar>( .... ) 
        );
    }

    const string serilogIOutputTemplate =
        "[{Timestamp:HH:mm:ss} {Level:u3}] [{Context}] {Message:lj}{NewLine}{Exception}";

    public async override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);

#if false

        PrepareAppHost(serilogIOutputTemplate);

        try
        {
            var _args = new DefaultActivationArguments(
                ApplicationLifetime is IClassicDesktopStyleApplicationLifetime _desktop
                    ? Json.ToObject<object>(_desktop.Args?.FirstOrDefault() ?? string.Empty)
                    : null);

            var activationService = Ioc.Default.GetRequiredService<IActivationService>();
            await activationService.ActivateAsync(_args).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            Debug.WriteLine($"[APP] :: {e.GetExceptionDescription()}");
        }

#else

        LaunchDecoy();

#endif

        base.OnFrameworkInitializationCompleted();
    }

    private static IHost _host;

    private static void PrepareAppHost(string serilogIOutputTemplate)
    {
        _host = new HostBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .UseServiceProviderFactory(new DryIocServiceProviderFactory())
            .ConfigureContainer<Container>(container => container.SetupDailyTrackerCoreModule().SetupAvaloniaHead())
            .UseSerilog((_, loggerConfiguration) =>
            {
                loggerConfiguration
                    .Enrich.FromLogContext()
                    .WriteTo.Async(_ => _.Debug(
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate));
                /*.WriteTo.Async(_ => _.File(
                    $"Logging.txt".GetFullPath(),
                    restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: serilogIOutputTemplate,
                    fileSizeLimitBytes: 10 * 1024 * 1024,
                    rollOnFileSizeLimit: true,
                    retainedFileCountLimit: 5))*/
                //.WriteTo.AppCenter(Serilog.Events.LogEventLevel.Verbose)

                if (!Design.IsDesignMode && !RuntimeInformation.FrameworkDescription.Contains("WebAssembly"))
                {
                    loggerConfiguration.WriteTo.Async(_ => _.UseDbLogService(
                        WeakReferenceMessenger.Default,
                        Path.Combine(Environment.CurrentDirectory, "LoggingDb.db"),
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate,
                        maxDatabaseSizeinBytes: 15 * 1024 * 1024));
                }
            })
            //.UseSerilog((_, loggerConfiguration) => loggerConfiguration
            //    .Enrich.FromLogContext()
            //    .WriteTo.Async(_ => _.Debug(
            //            restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
            //            outputTemplate: serilogIOutputTemplate)))
            .ConfigureAppConfiguration((_, configurationBuilder) =>
                configurationBuilder.AddJsonFile("appsettings.json", optional: true))
            .ConfigureServices((_, services) => services.AddMinimalMediator(
                _ => true, true, ServiceLifetime.Transient,
                [ExternalAssemblies.CoreModule, ExternalAssemblies.ApplicationLayer]))
            .Build();

        Ioc.Default.ConfigureServices(_host.Services);
    }

    private void LaunchDecoy()
    {
        PrepareAppHost(serilogIOutputTemplate);
        
        var content = /*new TextBlock()
{
    Text = "SomeText",
    TextAlignment = Avalonia.Media.TextAlignment.Center,
    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
};*/
            new DecoyWindow();

        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
            {
                var mainWindow = new Window
                {
                    WindowState = WindowState.Maximized,
                    Content = content,
                };

                desktop.MainWindow = mainWindow;
#if DEBUG
                mainWindow.AttachDevTools();
#endif
                break;
            }

            case ISingleViewApplicationLifetime singleViewPlatform:
                singleViewPlatform.MainView = content;
                break;
        }
    }

    public static TopLevel? GetTopLevel()
    {
        return Current?.ApplicationLifetime switch
        {
            IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow!,
            ISingleViewApplicationLifetime singleViewPlatform => TopLevel.GetTopLevel(singleViewPlatform.MainView),
            _ => null
        };
    }

    ValueTask IStartupControl.PrepareForDisplay()
    {
        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                desktop.MainWindow = new MainWindow();
                desktop.Exit += async (_, _) =>
                {
                    await _host.StopAsync();
                    _host.Dispose();
                };
                break;
            case ISingleViewApplicationLifetime singleViewPlatform:
                singleViewPlatform.MainView = new MainView();
                break;
        }

        return ValueTask.CompletedTask;
    }

    ValueTask<object> IStartupControl.GetMainNavigationFrame()
    {
        var _result = GetMainView()?.GetMainFrame;

        return _result is null
            ? throw new NotImplementedException("app can't start if no frame can be obtained")
            : ValueTask.FromResult<object>(_result);
    }

    ValueTask IStartupControl.Activate()
    {
        //TODO: check titlebar implementaion
        //_ = GetMainView()?.GetTitleBar;
        //_titleBar.WrapWindowAsTitlebar(null);

        return ValueTask.CompletedTask;
    }

    private MainView? GetMainView() => ApplicationLifetime switch
    {
        IClassicDesktopStyleApplicationLifetime { MainWindow: MainWindow mainWindow } => mainWindow.GetMainView(),
        ISingleViewApplicationLifetime { MainView: MainView mainView } => mainView,
        _ => null,
    };
}