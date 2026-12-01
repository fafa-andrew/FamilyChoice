using Domain.Entities.Customers;
using Domain.Entities.Products;
using Domain.Shared;

namespace Domain.Entities.Orders;

public sealed class Cart : OwnedBaseEntity
{
    private Cart() { }

    private readonly List<CartItem> _items = [];

    public string? Notes { get; private set; }

    public Customer Customer { get; private set; } = null!;
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    public static Cart Create(int customerId)
    {
        var cart = new Cart();
        cart.SetCustomerId(customerId);

        return cart;
    }

    public void AddItem(ProductVariant variant, int quantity)
    {
        Guard.AgainstNull(variant, nameof(variant));
        variant.EnsureCanBeOrdered();

        var existingItem = _items.SingleOrDefault(x => x.ProductVariantId == variant.Id);
        if (existingItem is not null)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            existingItem.SetQuantity(checked(existingItem.Quantity + quantity));

            return;
        }

        var item = CartItem.Create(variant.Id, quantity);
        _items.Add(item);
    }

    public void RemoveItem(int productVariantId)
    {
        var item = GetItem(productVariantId);
        _items.Remove(item);
    }

    public void UpdateItemQuantity(int productVariantId, int quantity)
    {
        var item = GetItem(productVariantId);
        item.SetQuantity(quantity);
    }

    public void SetNotes(string? notes)
    {
        Notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : Guard.AgainstBadString(
                notes,
                2000,
                nameof(notes),
                Regexes.AlphaNumericRegex,
                "Notes are invalid.");
    }

    public void ClearItems()
    {
        _items.Clear();
        Notes = null;
    }

    private CartItem GetItem(int productVariantId)
    {
        return _items.SingleOrDefault(x => x.ProductVariantId == productVariantId) 
               ?? throw new InvalidOperationException("Cart item does not exist.");
    }
}