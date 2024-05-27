using DailyTracker.Core.IocModules;
using DailyTracker.Infrastructure.AutofacModules;

namespace DailyTracker.IocModules;

public static class AvaloniaModule
{
    public static DryIoc.IContainer SetupAvaloniaHead(this DryIoc.IContainer container)
    {
        container.RegisterModule<ServicesModule>()
            .RegisterModule<NavigationModule>();

        return container;
    }
}
