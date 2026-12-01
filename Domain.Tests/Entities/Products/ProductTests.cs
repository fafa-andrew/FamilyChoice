using Domain.Entities.Products;
using Domain.Exceptions;

namespace Domain.Tests.Entities.Products;

public class ProductTests
{
    [Fact]
    public void Create_ValidValues_StartsActiveWithNoVariants()
    {
        var product = Product.Create("Gari", Category.Staples, "Gari");

        Assert.True(product.IsActive);
        Assert.Empty(product.Variants);
        Assert.Equal(Category.Staples, product.Category);
    }

    [Fact]
    public void Create_UndefinedCategory_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Product.Create("Gari", (Category)99));
    }

    [Fact]
    public void Deactivate_ThenActivate_TogglesIsActive()
    {
        var product = Product.Create("Gari", Category.Staples);

        product.Deactivate();
        Assert.False(product.IsActive);

        product.Activate();
        Assert.True(product.IsActive);
    }

    [Fact]
    public void AddVariant_LowercaseSku_StoresUppercaseAndAvailable()
    {
        var product = Product.Create("Gari", Category.Staples);

        var variant = product.AddVariant(" gari-5kg ", UnitOfMeasure.Kg, 5, 12000);

        Assert.Equal("GARI-5KG", variant.Sku);
        Assert.True(variant.IsAvailable);
        Assert.Single(product.Variants);
    }

    [Fact]
    public void AddVariant_DuplicateSkuDifferentCase_ThrowsDomainException()
    {
        var product = Product.Create("Gari", Category.Staples);
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);

        Assert.Throws<DomainException>(() => product.AddVariant("gari-5kg", UnitOfMeasure.Kg, 10, 22000));
    }

    [Fact]
    public void AddVariant_DuplicateUnitAndPackSize_ThrowsDomainException()
    {
        var product = Product.Create("Gari", Category.Staples);
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);

        Assert.Throws<DomainException>(() => product.AddVariant("GARI-5KG-B", UnitOfMeasure.Kg, 5, 12500));
    }

    [Fact]
    public void AddVariant_SameUnitDifferentPackSize_Succeeds()
    {
        var product = Product.Create("Gari", Category.Staples);
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);

        product.AddVariant("GARI-10KG", UnitOfMeasure.Kg, 10, 22000);

        Assert.Equal(2, product.Variants.Count);
    }

    [Theory]
    [InlineData("GARI 5KG")]
    [InlineData("GARI--5KG")]
    [InlineData("-GARI")]
    public void AddVariant_InvalidSku_Throws(string sku)
    {
        var product = Product.Create("Gari", Category.Staples);

        Assert.Throws<ArgumentException>(() => product.AddVariant(sku, UnitOfMeasure.Kg, 5, 12000));
    }

    [Theory]
    [InlineData(0, 12000)]
    [InlineData(5, 0)]
    public void AddVariant_PackSizeOrPriceNotPositive_Throws(long packSize, long pricePesewas)
    {
        var product = Product.Create("Gari", Category.Staples);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, packSize, pricePesewas));
    }

    [Fact]
    public void UpdateVariantPrice_ExistingSku_ChangesPrice()
    {
        var product = Product.Create("Gari", Category.Staples);
        var variant = product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);

        product.UpdateVariantPrice("gari-5kg", 13000);

        Assert.Equal(13000, variant.PricePesewas);
    }

    [Fact]
    public void UpdateVariantPrice_UnknownSku_ThrowsInvalidOperationException()
    {
        var product = Product.Create("Gari", Category.Staples);

        Assert.Throws<InvalidOperationException>(() => product.UpdateVariantPrice("RICE-5KG", 13000));
    }

    [Fact]
    public void MarkVariantUnavailable_ThenAvailable_TogglesIsAvailable()
    {
        var product = Product.Create("Gari", Category.Staples);
        var variant = product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);

        product.MarkVariantUnavailable("GARI-5KG");
        Assert.False(variant.IsAvailable);

        product.MarkVariantAvailable("GARI-5KG");
        Assert.True(variant.IsAvailable);
    }
}
