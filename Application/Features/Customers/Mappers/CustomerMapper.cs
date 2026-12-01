using Domain.Entities.Customers;
using Mapster;

namespace Application.Features.Customers;

public class CustomerMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Customer, CustomerDto>();
        config.NewConfig<CustomerCreateOrUpdateViewModel, CustomerDto>().TwoWays();
    }
}
