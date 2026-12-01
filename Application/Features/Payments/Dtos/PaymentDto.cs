using Application.Shared;
using Domain.Entities.Payments;

namespace Application.Features.Payments;

public class PaymentDto : OwnedBaseDto
{
    public int OrderId { get; set; }
    public PaymentMethod Method { get; set; }
    public MomoNetwork? Network { get; set; }
    public string? PayerPhone { get; set; }
    public long AmountPesewas { get; set; }
    public string? ProviderReference { get; set; }
    public PaymentStatus Status { get; set; }
    public string? OrderOrderNumber { get; set; }
    public string? CustomerFirstName { get; set; }
    public string? CustomerLastName { get; set; }
    public string CustomerName => $"{CustomerFirstName} {CustomerLastName}".Trim();
}
