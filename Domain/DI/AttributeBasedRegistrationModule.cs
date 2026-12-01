using System.Reflection;
using Autofac;
using Microsoft.Extensions.DependencyInjection;
using Module = Autofac.Module;

namespace Domain.DI;

public class AttributeBasedRegistrationModule(params Assembly[] assemblies) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        var typesWithAttribute = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => 
                t is {IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false} && 
                t.GetCustomAttribute<AutoRegisterAttribute>() is not null);

        foreach (var type in typesWithAttribute)
        {
            var attr = type.GetCustomAttribute<AutoRegisterAttribute>()!;
            var interfaces = type.GetInterfaces();
            var registration = builder.RegisterType(type);

            if (interfaces.Length == 0)
                registration.AsSelf();
            else
                registration.AsImplementedInterfaces();

            switch (attr.Lifetime)
            {
                case ServiceLifetime.Singleton:
                    registration.SingleInstance();
                    break;
                case ServiceLifetime.Scoped:
                    registration.InstancePerLifetimeScope();
                    break;
                case ServiceLifetime.Transient:
                    registration.InstancePerDependency();
                    break;
            }
        }
    }
}