namespace Application.Abstractions.Integrations;

public interface IPaymentGatewayService
{
    Task CheckoutAsync(string id, CancellationToken ct = default); 
}