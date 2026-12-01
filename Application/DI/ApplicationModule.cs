using Autofac;
using Domain.DI;

namespace Application.DI;

public class ApplicationModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterModule(new AttributeBasedRegistrationModule(
            typeof(ApplicationModule).Assembly
        ));
    }
}