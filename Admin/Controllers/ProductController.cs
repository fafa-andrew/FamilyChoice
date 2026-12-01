using Application.Abstractions.Data;
using Application.Abstractions.Identity.Auth;
using Application.Features.Products;
using Application.Shared;
using Domain.Entities.Products;
using Domain.Exceptions;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;
using Vereyon.Web;

namespace Admin.Controllers;

public class ProductController(
    IFlashMessage flashMessage,
    IUserProvider userProvider,
    IMapper mapper,
    ISelectListFactory selectListFactory,
    IProductService productService)
    : BaseController(flashMessage, userProvider)
{
    private const string DuplicateSkuMessage = "That SKU is already used by another product.";

    public async Task<ActionResult> Index(Category? category, string? search, int? page)
    {
        var term = search?.Trim();
        var result = await productService.AllByPageAsync(
            q => ApplyFilters(q, category, term).Include(x => x.Variants),
            skip: page ?? 1);

        ViewBag.Category = category;
        ViewBag.Search = term;
        ViewBag.CategoryList = selectListFactory.GetEnumList<Category>(doPascalSpacing: true);

        return View(result.ToPagedList());
    }

    public ActionResult Create()
    {
        SetCategoryList();
        return View(new ProductCreateOrUpdateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Create(ProductCreateOrUpdateViewModel viewModel, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            FlashValidationError(ModelState);
            SetCategoryList();
            return View(viewModel);
        }

        try
        {
            var dto = mapper.Map<ProductDto>(viewModel);
            var product = await productService.CreateAsync(dto, ct);

            FlashSuccess("Product added. Now add its sizes and prices.");
            return RedirectToAction(nameof(Details), new { id = product.Id });
        }
        catch (Exception e) when (e is DomainException or ArgumentException)
        {
            FlashError(e.Message);
        }

        SetCategoryList();
        return View(viewModel);
    }

    public async Task<ActionResult> Edit(int id, CancellationToken ct)
    {
        try
        {
            var product = await productService.GetAsync(id, ct: ct);
            var viewModel = mapper.Map<ProductCreateOrUpdateViewModel>(product);

            SetCategoryList();
            return View(viewModel);
        }
        catch (RecordNotFoundException)
        {
            FlashError("That product no longer exists.");
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Edit(int id, ProductCreateOrUpdateViewModel viewModel, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            FlashValidationError(ModelState);
            SetCategoryList();
            return View(viewModel);
        }

        try
        {
            var dto = mapper.Map<ProductDto>(viewModel);
            await productService.UpdateAsync(dto, ct);

            FlashSuccess("Product updated.");
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception e) when (e is DomainException or ArgumentException or RecordNotFoundException)
        {
            FlashError(e.Message);
        }

        SetCategoryList();
        return View(viewModel);
    }

    public async Task<ActionResult> Details(int id, CancellationToken ct)
    {
        try
        {
            var product = await productService.GetWithVariantsAsync(id, ct);

            ViewBag.UnitList = selectListFactory.GetEnumList<UnitOfMeasure>(doPascalSpacing: true);
            ViewBag.NewVariant = new ProductVariantCreateViewModel { ProductId = id };

            return View(product);
        }
        catch (RecordNotFoundException)
        {
            FlashError("That product no longer exists.");
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Activate(int id, CancellationToken ct)
    {
        return await RunAsync(id, () => productService.ActivateAsync(id, ct), "Product is now on sale.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Deactivate(int id, CancellationToken ct)
    {
        return await RunAsync(id, () => productService.DeactivateAsync(id, ct), "Product is hidden from customers.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> AddVariant(int id, ProductVariantCreateViewModel viewModel, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            FlashValidationError(ModelState);
            return RedirectToAction(nameof(Details), new { id });
        }

        viewModel.ProductId = id;
        var dto = mapper.Map<ProductVariantDto>(viewModel);

        return await RunAsync(id, () => productService.AddVariantAsync(dto, ct), "Size added.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> UpdatePrice(int id, ProductVariantPriceViewModel viewModel, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            FlashValidationError(ModelState);
            return RedirectToAction(nameof(Details), new { id });
        }

        var pricePesewas = MoneyConverter.ToPesewas(viewModel.Price);

        return await RunAsync(
            id,
            () => productService.UpdateVariantPriceAsync(id, viewModel.Sku, pricePesewas, ct),
            "Price updated.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> MarkAvailable(int id, string sku, CancellationToken ct)
    {
        return await RunAsync(id, () => productService.MarkVariantAvailableAsync(id, sku, ct), "Size is available again.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> MarkUnavailable(int id, string sku, CancellationToken ct)
    {
        return await RunAsync(id, () => productService.MarkVariantUnavailableAsync(id, sku, ct), "Size marked unavailable.");
    }

    private async Task<ActionResult> RunAsync(int id, Func<Task> action, string successMessage)
    {
        try
        {
            await action();
            FlashSuccess(successMessage);
        }
        catch (DbUpdateException)
        {
            FlashError(DuplicateSkuMessage);
        }
        catch (Exception e) when (e is DomainException or ArgumentException or InvalidOperationException or RecordNotFoundException)
        {
            FlashError(e.Message);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private void SetCategoryList()
    {
        ViewBag.CategoryList = selectListFactory.GetEnumList<Category>(doPascalSpacing: true);
    }

    private static IQueryable<Product> ApplyFilters(IQueryable<Product> query, Category? category, string? term)
    {
        if (category is { } value) query = query.Where(x => x.Category == value);
        if (!string.IsNullOrEmpty(term))
        {
            var pattern = $"%{term}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, pattern) ||
                (x.LocalName != null && EF.Functions.ILike(x.LocalName, pattern)));
        }

        return query;
    }
}
