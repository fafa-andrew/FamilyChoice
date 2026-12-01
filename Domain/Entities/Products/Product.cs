using Domain.Exceptions;
using Domain.Shared;

namespace Domain.Entities.Products;

public sealed class Product : BaseEntity
{
    private Product() { }

    private readonly List<ProductVariant> _variants = [];

    public string Name { get; private set; } = null!;
    public string? LocalName { get; private set; }
    public Category Category { get; private set; }
    public bool IsActive { get; private set; }

    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();

    public static Product Create(string name, Category category, string? localName = null)
    {
        var product = new Product();

        product.SetName(name);
        product.SetCategory(category);
        product.SetLocalName(localName);
        product.IsActive = true;

        return product;
    }

    public void SetName(string name)
    {
        Name = Guard.AgainstBadString(
            name,
            250,
            nameof(name),
            Regexes.AlphaNumericRegex,
            "Product name is invalid.");
    }

    public void SetLocalName(string? localName)
    {
        LocalName = string.IsNullOrWhiteSpace(localName)
            ? null
            : Guard.AgainstBadString(
                localName,
                250,
                nameof(localName),
                Regexes.AlphaNumericRegex,
                "Local name is invalid.");
    }

    public void SetCategory(Category category)
    {
        if (!Enum.IsDefined(category)) throw new ArgumentOutOfRangeException(nameof(category));
        Category = category;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public ProductVariant AddVariant(string sku, UnitOfMeasure unit, long packSize, long pricePesewas)
    {
        var variant = ProductVariant.Create(sku, unit, packSize, pricePesewas);

        if (_variants.Any(x => x.Sku == variant.Sku))
            throw new DomainException($"A variant with SKU {variant.Sku} already exists on this product.");

        if (_variants.Any(x => x.Unit == variant.Unit && x.PackSize == variant.PackSize))
            throw new DomainException($"A {variant.PackSize} {variant.Unit} variant already exists on this product.");

        _variants.Add(variant);
        return variant;
    }

    public void UpdateVariantPrice(string sku, long pricePesewas)
    {
        var variant = GetVariant(sku);
        variant.SetPrice(pricePesewas);
    }

    public void MarkVariantAvailable(string sku)
    {
        var variant = GetVariant(sku);
        variant.MarkAvailable();
    }

    public void MarkVariantUnavailable(string sku)
    {
        var variant = GetVariant(sku);
        variant.MarkUnavailable();
    }

    private ProductVariant GetVariant(string sku)
    {
        var normalizedSku = ProductVariant.NormalizeSku(sku);

        return _variants.SingleOrDefault(x => x.Sku == normalizedSku)
               ?? throw new InvalidOperationException("Product variant does not exist.");
    }
}
