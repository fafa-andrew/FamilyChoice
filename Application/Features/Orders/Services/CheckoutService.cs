using Application.Abstractions.Data.Repositories;
using Application.Abstractions.Identity;
using Application.Abstractions.Utils;
using Domain.DI;
using Domain.Entities.Orders;
using Domain.Entities.Payments;
using Domain.Entities.Products;
using Domain.Exceptions;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Orders;

public interface ICheckoutService
{
    Task<OrderDto> CompleteAsync(CheckoutRequest request, CancellationToken ct = default);
}

[AutoRegister]
public sealed class CheckoutService(
    ICustomerRepository customerRepository,
    IBaseRepository<Cart> cartRepository,
    IBaseRepository<Order> orderRepository,
    IBaseRepository<Payment> paymentRepository,
    IIdentityService identityService,
    IUnitOfWork unitOfWork,
    ICodeGenerator codeGenerator,
    IMapper mapper) : ICheckoutService
{
    private const string OrderNumberPrefix = "FC";
    private const int OrderNumberCodeLength = 5;

    public async Task<OrderDto> CompleteAsync(CheckoutRequest request, CancellationToken ct = default)
    {
        var customer = await customerRepository.GetAsync(request.CustomerId, ct: ct);

        var user = await identityService.FindByIdAsync(customer.UserId);
        var phoneNumber = user?.PhoneNumber;
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new DomainException("The customer's account has no phone number.");

        var carts = cartRepository.All(q => q
            .Include(x => x.Items)
            .ThenInclude(x => x.ProductVariant)
            .ThenInclude(x => x.Product), track: true);

        var cart = await carts.SingleOrDefaultAsync(x => x.CustomerId == request.CustomerId, ct);
        if (cart is null || cart.Items.Count == 0) throw new InvalidOperationException("Your cart is empty.");

        var lines = cart.Items.Select(x => (Variant: x.ProductVariant, x.Quantity)).ToList();

        var orderNumber = GenerateOrderNumber();
        var order = Order.Create(
            orderNumber,
            customer.Id,
            customer.Location,
            customer.Landmark,
            phoneNumber,
            request.DeliveryFeePesewas,
            cart.Notes,
            lines);

        if (request.AmountPaidPesewas != order.TotalPesewas)
            throw new DomainException(
                $"Amount paid {request.AmountPaidPesewas} does not match the order total {order.TotalPesewas}.");

        await unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            await orderRepository.AddAsync(order);
            await unitOfWork.SaveChangesAsync(token);

            var payment = Payment.Create(order, request.Method, request.ProviderReference, request.Network, request.PayerPhone);
            await paymentRepository.AddAsync(payment);

            cart.ClearItems();
        }, ct);

        return mapper.Map<OrderDto>(order);
    }

    private string GenerateOrderNumber()
    {
        var code = codeGenerator.Generate(true, OrderNumberCodeLength);
        return $"{OrderNumberPrefix}-{DateTime.UtcNow:yyyyMMdd}-{code}";
    }
}
