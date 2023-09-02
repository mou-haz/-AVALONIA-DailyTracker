using System.Reflection;
using System.Text;
using DailyTracker.Base.Application.CQRS.Commands;
using DailyTracker.Base.Application.CQRS.Queries;
using DailyTracker.Infrastructure.AutofacModules.Helpers;
using DailyTracker.Infrastructure.CQRS.Decorators.Logging;
using MediatR;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;

namespace DailyTracker.Infrastructure.AutofacModules;

internal sealed class MediatorModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder
            .RegisterType<Mediator>()
            .As<IMediator>()
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(typeof(IMediator).GetTypeInfo().Assembly).AsImplementedInterfaces();
        
        var mediatrOpenTypes = new[]
        {
                typeof(IRequestHandler<,>),
                typeof(INotificationHandler<>),
                typeof(IQueryHandler<,>),
                typeof(ICommandHandler<>),
                typeof(IStreamRequestHandler<,>)
        };

        var configuration = MediatRConfigurationBuilder
           .Create(ExternalAssemblies.ApplicationLayer)
           .WithAllOpenGenericHandlerTypesRegistered()
           .Build();

        TypeInfo[] genericRequestHandlers = null;
        builder.RegisterMediatR(configuration);
        try
        {
            genericRequestHandlers = ExternalAssemblies.ApplicationLayer
            .DefinedTypes
            .Where(IsGenericMediatorHandler)
            .ToArray();
        }
        catch (ReflectionTypeLoadException ex)
        {
            StringBuilder sb = new StringBuilder();
            foreach (Exception exSub in ex.LoaderExceptions)
            {
                sb.AppendLine(exSub.Message);
                if (exSub is FileNotFoundException exFileNotFound)
                {
                    if (!string.IsNullOrEmpty(exFileNotFound.FusionLog))
                    {
                        sb.AppendLine("Fusion Log:");
                        sb.AppendLine(exFileNotFound.FusionLog);
                    }
                }
                sb.AppendLine();
            }
            var errorMessage = sb.ToString();
            //Display or log the error based on your application.
        }

        foreach (var genericRequestHandler in genericRequestHandlers)
        {
            builder
                .RegisterGeneric(genericRequestHandler)
                .AsImplementedInterfaces();
        }

        bool IsGenericMediatorHandler(Type t)
        {
            return
                t.IsGenericTypeDefinition &&
                t.GetInterfaces().Any(i =>
                {
                    return
                        i.IsGenericType &&
                        mediatrOpenTypes.Contains(i.GetGenericTypeDefinition());
                });
        }

        //builder.RegisterGenericDecorator(typeof(UnitOfWorkCommandHandlerDecorator<>), typeof(IRequestHandler<>));
        //builder.RegisterGenericDecorator(typeof(UnitOfWorkCommandHandlerDecorator<,>), typeof(IRequestHandler<,>));
        
        builder.RegisterGenericDecorator(typeof(LoggingRequestHandlerDecorator<>), typeof(IRequestHandler<>));
        builder.RegisterGenericDecorator(typeof(LoggingRequestHandlerDecorator<,>), typeof(IRequestHandler<,>));

        //builder.RegisterGenericDecorator(typeof(DiagnosticQueryHandlerDecorator<,>), typeof(IRequestHandler<,>));

        builder.RegisterType<DomainEventsDispatcher>().AsImplementedInterfaces();
        builder.RegisterType<DomainEventsProvider>().AsImplementedInterfaces();
    }
}