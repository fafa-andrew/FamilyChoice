using Application.Abstractions.Data.Repositories;
using Domain.DI;
using Domain.Entities.Orders;
using Domain.Entities.Products;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Carts;

public interface ICartService
{
    Task<CartDto> GetAsync(int customerId, CancellationToken ct = default);
    Task AddItemAsync(int customerId, int productVariantId, int quantity, CancellationToken ct = default);
    Task UpdateItemQuantityAsync(int customerId, int productVariantId, int quantity, CancellationToken ct = default);
    Task RemoveItemAsync(int customerId, int productVariantId, CancellationToken ct = default);
    Task SetNotesAsync(int customerId, string? notes, CancellationToken ct = default);
    Task ClearAsync(int customerId, CancellationToken ct = default);
}

[AutoRegister]
public sealed class CartService(
    IBaseRepository<Cart> cartRepository,
    IBaseRepository<ProductVariant> productVariantRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : ICartService
{
    public async Task<CartDto> GetAsync(int customerId, CancellationToken ct = default)
    {
        var cart = await FindCartAsync(customerId, false, ct);
        if (cart is null) return new CartDto { CustomerId = customerId };

        return mapper.Map<CartDto>(cart);
    }

    public async Task AddItemAsync(int customerId, int productVariantId, int quantity, CancellationToken ct = default)
    {
        var variant = await productVariantRepository.GetAsync(productVariantId, false, q => q.Include(x => x.Product), ct);
        var cart = await GetOrCreateCartAsync(customerId, ct);

        cart.AddItem(variant, quantity);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateItemQuantityAsync(int customerId, int productVariantId, int quantity, CancellationToken ct = default)
    {
        var cart = await GetExistingCartAsync(customerId, ct);
        cart.UpdateItemQuantity(productVariantId, quantity);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RemoveItemAsync(int customerId, int productVariantId, CancellationToken ct = default)
    {
        var cart = await GetExistingCartAsync(customerId, ct);
        cart.RemoveItem(productVariantId);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SetNotesAsync(int customerId, string? notes, CancellationToken ct = default)
    {
        var cart = await GetOrCreateCartAsync(customerId, ct);
        cart.SetNotes(notes);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ClearAsync(int customerId, CancellationToken ct = default)
    {
        var cart = await FindCartAsync(customerId, true, ct);
        if (cart is null) return;

        cart.ClearItems();

        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Cart> GetOrCreateCartAsync(int customerId, CancellationToken ct)
    {
        var cart = await FindCartAsync(customerId, true, ct);
        if (cart is not null) return cart;

        var newCart = Cart.Create(customerId);
        await cartRepository.AddAsync(newCart);

        return newCart;
    }

    private async Task<Cart> GetExistingCartAsync(int customerId, CancellationToken ct)
    {
        var cart = await FindCartAsync(customerId, true, ct);
        return cart ?? throw new InvalidOperationException("Your cart is empty.");
    }

    private async Task<Cart?> FindCartAsync(int customerId, bool track, CancellationToken ct)
    {
        var carts = cartRepository.All(q => q
            .Include(x => x.Items)
            .ThenInclude(x => x.ProductVariant)
            .ThenInclude(x => x.Product), track);

        return await carts.SingleOrDefaultAsync(x => x.CustomerId == customerId, ct);
    }
}
