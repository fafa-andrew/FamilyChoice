using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Application.Shared;
using Domain.DI;
using Domain.Entities.Products;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Products;

public interface IProductService : IFeatureService<ProductDto>, IGetAndDeleteService<Product, ProductDto>
{
    Task<ProductDto> GetWithVariantsAsync(int id, CancellationToken ct = default);
    Task ActivateAsync(int id, CancellationToken ct = default);
    Task DeactivateAsync(int id, CancellationToken ct = default);
    Task<ProductVariantDto> AddVariantAsync(ProductVariantDto dto, CancellationToken ct = default);
    Task UpdateVariantPriceAsync(int productId, string sku, long pricePesewas, CancellationToken ct = default);
    Task MarkVariantAvailableAsync(int productId, string sku, CancellationToken ct = default);
    Task MarkVariantUnavailableAsync(int productId, string sku, CancellationToken ct = default);
}

[AutoRegister]
public sealed class ProductService(
    IBaseRepository<Product> productRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : GetAndDeleteService<Product, ProductDto>(productRepository, unitOfWork, mapper), IProductService
{
    private readonly IBaseRepository<Product> _productRepository = productRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<ProductDto> CreateAsync(ProductDto dto, CancellationToken ct = default)
    {
        var product = Product.Create(dto.Name, dto.Category, dto.LocalName);

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync(ct);

        return _mapper.Map<ProductDto>(product);
    }

    public async Task UpdateAsync(ProductDto dto, CancellationToken ct = default)
    {
        var product = await _productRepository.GetAsync(dto.Id, true, ct: ct);

        product.SetName(dto.Name);
        product.SetLocalName(dto.LocalName);
        product.SetCategory(dto.Category);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ProductDto> GetWithVariantsAsync(int id, CancellationToken ct = default)
    {
        var product = await GetProductWithVariantsAsync(id, false, ct);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task ActivateAsync(int id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetAsync(id, true, ct: ct);
        product.Activate();

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeactivateAsync(int id, CancellationToken ct = default)
    {
        var product = await _productRepository.GetAsync(id, true, ct: ct);
        product.Deactivate();

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ProductVariantDto> AddVariantAsync(ProductVariantDto dto, CancellationToken ct = default)
    {
        var product = await GetProductWithVariantsAsync(dto.ProductId, true, ct);
        var variant = product.AddVariant(dto.Sku, dto.Unit, dto.PackSize, dto.PricePesewas);

        await _unitOfWork.SaveChangesAsync(ct);

        return _mapper.Map<ProductVariantDto>(variant);
    }

    public async Task UpdateVariantPriceAsync(int productId, string sku, long pricePesewas, CancellationToken ct = default)
    {
        var product = await GetProductWithVariantsAsync(productId, true, ct);
        product.UpdateVariantPrice(sku, pricePesewas);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task MarkVariantAvailableAsync(int productId, string sku, CancellationToken ct = default)
    {
        var product = await GetProductWithVariantsAsync(productId, true, ct);
        product.MarkVariantAvailable(sku);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task MarkVariantUnavailableAsync(int productId, string sku, CancellationToken ct = default)
    {
        var product = await GetProductWithVariantsAsync(productId, true, ct);
        product.MarkVariantUnavailable(sku);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Product> GetProductWithVariantsAsync(int id, bool track, CancellationToken ct)
    {
        return await _productRepository.GetAsync(id, track, q => q.Include(x => x.Variants), ct);
    }
}
