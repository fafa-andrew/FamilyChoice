using Domain.Entities.Payments;
using Mapster;

namespace Application.Features.Payments;

public class PaymentMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Payment, PaymentDto>();
    }
}
