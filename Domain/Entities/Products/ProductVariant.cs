using Domain.Entities.Orders;
using Domain.Exceptions;
using Domain.Shared;

namespace Domain.Entities.Products;

public sealed class ProductVariant : BaseEntity
{
    private ProductVariant() { }

    private readonly List<CartItem> _cartItems = [];
    private readonly List<OrderItem> _orderItems = [];

    public int ProductId { get; private set; }
    public string Sku { get; private set; } = null!;
    public UnitOfMeasure Unit { get; private set; }
    public long PackSize { get; private set; }
    public long PricePesewas { get; private set; }
    public bool IsAvailable { get; private set; }

    public Product Product { get; private set; } = null!;
    public IReadOnlyCollection<CartItem> CartItems => _cartItems.AsReadOnly();
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    internal static ProductVariant Create(
        string sku,
        UnitOfMeasure unit,
        long packSize,
        long pricePesewas)
    {
        var variant = new ProductVariant();

        variant.SetSku(sku);
        variant.SetUnit(unit);
        variant.SetPackSize(packSize);
        variant.SetPrice(pricePesewas);
        variant.IsAvailable = true;

        return variant;
    }

    internal static string NormalizeSku(string sku)
    {
        var trimmed = Guard.AgainstNull(sku, nameof(sku)).Trim();
        return trimmed.ToUpperInvariant();
    }

    internal void EnsureCanBeOrdered()
    {
        var product = Product ?? throw new InvalidOperationException("ProductVariant.Product must be loaded.");

        if (!IsAvailable || !product.IsActive)
            throw new DomainException($"{product.Name} ({Sku}) is not available.");
    }

    internal void SetPrice(long pricePesewas)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pricePesewas);
        PricePesewas = pricePesewas;
    }

    internal void MarkAvailable()
    {
        IsAvailable = true;
    }

    internal void MarkUnavailable()
    {
        IsAvailable = false;
    }

    private void SetSku(string sku)
    {
        var normalizedSku = NormalizeSku(sku);

        Sku = Guard.AgainstBadString(
            normalizedSku,
            50,
            nameof(sku),
            Regexes.SkuRegex,
            "SKU is invalid.");
    }

    private void SetUnit(UnitOfMeasure unit)
    {
        if (!Enum.IsDefined(unit)) throw new ArgumentOutOfRangeException(nameof(unit));
        Unit = unit;
    }

    private void SetPackSize(long packSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packSize);
        PackSize = packSize;
    }
}
