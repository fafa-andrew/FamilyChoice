using Application.Features.Payments;
using Application.Shared;
using Domain.Entities.Orders;

namespace Application.Features.Orders;

public class OrderDto : OwnedBaseDto
{
    public string OrderNumber { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string? Landmark { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public long SubtotalPesewas { get; set; }
    public long DeliveryFeePesewas { get; set; }
    public long TotalPesewas { get; set; }
    public string? Notes { get; set; }
    public OrderStatus Status { get; set; }
    public string CustomerFirstName { get; set; } = null!;
    public string CustomerLastName { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = [];
    public List<PaymentDto> Payments { get; set; } = [];
    public string CustomerName => $"{CustomerFirstName} {CustomerLastName}";
}
