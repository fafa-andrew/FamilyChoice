using Application.Features.Orders;

namespace Application.Features.Customers;

public sealed record CustomerDetails(
    CustomerDto Customer,
    string? Email,
    string? PhoneNumber,
    IReadOnlyList<OrderDto> Orders,
    long SpentPesewas)
{
    public int OrderCount => Orders.Count;
}
