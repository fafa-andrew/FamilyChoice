using Application.Abstractions.Data.Repositories;
using Application.Shared;
using Autofac;
using Domain.DI;
using Infrastructure.Data.Repositories;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.DI;

public class InfrastructureModule(IConfiguration configuration) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterModule(new AttributeBasedRegistrationModule(
            typeof(InfrastructureModule).Assembly
        ));

        builder.RegisterType<AppClaimsPrincipalFactory>()
            .As<IUserClaimsPrincipalFactory<ApplicationUser>>()
            .InstancePerLifetimeScope();

        builder.RegisterGeneric(typeof(BaseRepository<>))
            .As(typeof(IBaseRepository<>))
            .InstancePerLifetimeScope();
        
    }
}