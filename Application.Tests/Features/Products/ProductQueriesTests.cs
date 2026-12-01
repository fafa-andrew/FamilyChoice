using Application.Features.Products;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;

namespace Application.Tests.Features.Products;

public class ProductQueriesTests
{
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    public async Task WhereAvailableForPurchase_ProductAndVariantAvailability_ReturnsOnlyOrderableProducts(
        bool isActive,
        bool isAvailable,
        bool expectedIncluded)
    {
        var product = Product.Create("Gari", Category.Staples);
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        if (!isActive) product.Deactivate();
        if (!isAvailable) product.MarkVariantUnavailable("GARI-5KG");
        Product[] products = [product];
        var query = new TestAsyncEnumerable<Product>(products);

        var availableForPurchase = query.WhereAvailableForPurchase();
        var result = await availableForPurchase.ToListAsync();

        if (expectedIncluded)
            result.Should().ContainSingle().Which.Should().BeSameAs(product);
        else
            result.Should().BeEmpty();
    }

    [Fact]
    public async Task WhereAvailableForPurchase_ActiveProductWithoutVariants_ExcludesProduct()
    {
        var product = Product.Create("Gari", Category.Staples);
        Product[] products = [product];
        var query = new TestAsyncEnumerable<Product>(products);

        var availableForPurchase = query.WhereAvailableForPurchase();
        var result = await availableForPurchase.ToListAsync();

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task WhereAvailableForPurchase_ProductWithAvailableAndUnavailableVariants_IncludesProductOnce()
    {
        var product = Product.Create("Gari", Category.Staples);
        product.AddVariant("GARI-5KG", UnitOfMeasure.Kg, 5, 12000);
        product.AddVariant("GARI-10KG", UnitOfMeasure.Kg, 10, 22000);
        product.MarkVariantUnavailable("GARI-5KG");
        Product[] products = [product];
        var query = new TestAsyncEnumerable<Product>(products);

        var availableForPurchase = query.WhereAvailableForPurchase();
        var result = await availableForPurchase.ToListAsync();

        result.Should().ContainSingle().Which.Should().BeSameAs(product);
    }

    [Fact]
    public async Task WhereAvailableForPurchase_ComposedWithCategoryAndLocalNameSearch_ReturnsOnlyMatchingOrderableProduct()
    {
        var matching = Product.Create("Cocoyam leaves", Category.Vegetables, "Kontomire");
        matching.AddVariant("KONTOMIRE-BUNCH", UnitOfMeasure.Pack, 1, 1500);
        var inactive = Product.Create("Cocoyam leaves", Category.Vegetables, "Kontomire");
        inactive.AddVariant("KONTOMIRE-INACTIVE", UnitOfMeasure.Pack, 1, 1500);
        inactive.Deactivate();
        var unavailable = Product.Create("Cocoyam leaves", Category.Vegetables, "Kontomire");
        unavailable.AddVariant("KONTOMIRE-UNAVAILABLE", UnitOfMeasure.Pack, 1, 1500);
        unavailable.MarkVariantUnavailable("KONTOMIRE-UNAVAILABLE");
        var otherCategory = Product.Create("Kontomire seasoning", Category.Spices);
        otherCategory.AddVariant("SEASONING-PACK", UnitOfMeasure.Pack, 1, 2000);
        var otherName = Product.Create("Tomatoes", Category.Vegetables);
        otherName.AddVariant("TOMATOES-PACK", UnitOfMeasure.Pack, 1, 2500);
        Product[] products = [matching, inactive, unavailable, otherCategory, otherName];
        var query = new TestAsyncEnumerable<Product>(products);

        var availableForPurchase = query.WhereAvailableForPurchase();
        var filtered = availableForPurchase.ApplyFilter(Category.Vegetables, "  KONTOMIRE  ");
        var result = await filtered.ToListAsync();

        result.Should().ContainSingle().Which.Should().BeSameAs(matching);
    }
}
