using DailyTracker.Core.IocModules;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.Infrastructure.IocModules;
using NavigationModule = DailyTracker.Infrastructure.IocModules.NavigationModule;
using ServicesModule = DailyTracker.Infrastructure.IocModules.ServicesModule;

namespace DailyTracker.IocModules;

public static class AvaloniaModule
{
    public static DryIoc.IContainer SetupAvaloniaHead(this DryIoc.IContainer container) =>
        container
            .RegisterModule<ServicesModule>()
            .RegisterModule<NavigationModule>();
}