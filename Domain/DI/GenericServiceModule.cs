using System.Reflection;
using Autofac;
using Module = Autofac.Module;

namespace Domain.DI;

public class GenericServiceModule(params Assembly[] assemblies) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes()
                .Where(t =>
                    t.IsClass &&
                    !t.IsAbstract &&
                    t.IsGenericTypeDefinition &&
                    t.Namespace != null &&
                    !t.Namespace.StartsWith("Microsoft.") &&
                    !t.Namespace.StartsWith("System."));

            foreach (var item in types)
            {
                var interfaces = item.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() != typeof(IDisposable))
                    .Select(i => i.GetGenericTypeDefinition());

                foreach (var iface in interfaces)
                {
                    builder.RegisterGeneric(item)
                        .As(iface)
                        .InstancePerLifetimeScope();
                }
            }
        }
    }
}
