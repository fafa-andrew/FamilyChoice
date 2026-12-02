using System.Security.Cryptography;
using Application.Abstractions.Cache;
using Application.Abstractions.Carts;
using Application.Features.Carts;
using Domain.DI;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services.Carts;

[AutoRegister]
public sealed class CachedCartStoreService(ICache cache, IHttpContextAccessor httpContextAccessor) : ICartStore
{
    private const string CookieName = "__Host-FamilyChoice.GuestCart";
    private const string CacheKeyPrefix = "familychoice:website:guest-cart:";
    private static readonly TimeSpan Lifetime = TimeSpan.FromDays(30);

    private CachedCart? _cart;
    private string? _cartId;

    public async Task<CachedCart> GetAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (_cart is not null) return _cart;

        var context = GetHttpContext();
        var cookieValue = context.Request.Cookies[CookieName];
        if (IsValidCartId(cookieValue))
        {
            var cartId = cookieValue?.ToUpperInvariant();
            var cacheKey = $"{CacheKeyPrefix}{cartId}";
            var storedCart = await cache.GetAsync<CachedCart>(cacheKey);
            if (storedCart is not null)
            {
                _cartId = cartId;
                _cart = storedCart;
                return storedCart;
            }
        }

        _cart = CreateEmptyCart();
        return _cart;
    }

    public async Task SaveAsync(CachedCart cart, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(cart);
        ct.ThrowIfCancellationRequested();

        var context = GetHttpContext();
        EnsureResponseCanSetCookie(context);
        await GetAsync(ct);

        var cartId = _cartId ?? CreateCartId();
        var cacheKey = $"{CacheKeyPrefix}{cartId}";
        await cache.SetAsync(cacheKey, cart, Lifetime);

        var cookieOptions = CreateCookieOptions();
        cookieOptions.MaxAge = Lifetime;
        cookieOptions.Expires = DateTimeOffset.UtcNow.Add(Lifetime);
        context.Response.Cookies.Append(CookieName, cartId, cookieOptions);

        _cartId = cartId;
        _cart = cart;
    }

    public async Task ClearAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var context = GetHttpContext();
        EnsureResponseCanSetCookie(context);
        await GetAsync(ct);

        if (_cartId is not null)
        {
            var cacheKey = $"{CacheKeyPrefix}{_cartId}";
            await cache.RemoveAsync(cacheKey);
        }

        var cookieOptions = CreateCookieOptions();
        context.Response.Cookies.Delete(CookieName, cookieOptions);

        _cartId = null;
        _cart = CreateEmptyCart();
    }

    private HttpContext GetHttpContext()
    {
        return httpContextAccessor.HttpContext
               ?? throw new InvalidOperationException("Guest baskets require an HTTP request.");
    }

    private static void EnsureResponseCanSetCookie(HttpContext context)
    {
        if (context.Response.HasStarted)
            throw new InvalidOperationException("The basket must be saved before the response starts.");
    }

    private static bool IsValidCartId(string? cartId)
    {
        if (cartId is null || cartId.Length != 64) return false;

        foreach (var character in cartId)
        {
            if (!char.IsAsciiHexDigit(character)) return false;
        }

        return true;
    }

    private static string CreateCartId()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToHexString(bytes);
    }

    private static CachedCart CreateEmptyCart()
    {
        var quantities = new Dictionary<int, int>();
        return new CachedCart(quantities, null);
    }

    private static CookieOptions CreateCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            IsEssential = true
        };
    }
}
