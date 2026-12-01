using Autofac;
using Module = Autofac.Module;

namespace Shared.DI;

public sealed class SharedModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<SelectListFactory>()
            .As<ISelectListFactory>()
            .InstancePerLifetimeScope();
    }
}