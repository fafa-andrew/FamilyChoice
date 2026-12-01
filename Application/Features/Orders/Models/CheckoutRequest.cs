using Domain.Entities.Payments;

namespace Application.Features.Orders;

public sealed record CheckoutRequest(
    int CustomerId,
    long DeliveryFeePesewas,
    PaymentMethod Method,
    MomoNetwork? Network,
    string? PayerPhone,
    string ProviderReference,
    long AmountPaidPesewas);
