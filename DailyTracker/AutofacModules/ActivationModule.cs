namespace DailyTracker.Infrastructure.AutofacModules;

internal sealed class ActivationModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<ActivationService>().As<IActivationService>().InstancePerLifetimeScope();

        builder.RegisterType<DefaultActivationHandler>().As<ActivationHandler<DefaultActivationArguments>>().InstancePerDependency();

        builder.Register((continer, context) =>
        {
            var _current = Avalonia.Application.Current;
            if (_current is IStartupControl _startup)
            {
                return _startup;
            }

            throw new ArgumentException("Current App doesn't implement IStartupControl");
        }).As<IStartupControl>().SingleInstance();
    }
}