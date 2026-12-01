using Autofac;
using System.Reflection;
using Mapster;
using MapsterMapper;
using Module = Autofac.Module;

namespace Infrastructure.DI;

public sealed class MapsterModule(params Assembly[] assemblies) : Module
{

    protected override void Load(ContainerBuilder builder)
    {
        var config = new TypeAdapterConfig();
        config.Scan(assemblies);
        config.Default.MapToConstructor(true);
        builder.RegisterInstance(config).AsSelf().SingleInstance();
        builder.RegisterType<Mapper>().As<IMapper>().SingleInstance();
    }
}