using Microsoft.Extensions.Caching.Memory;
using PhoenixRewards.Models;

namespace PhoenixRewards.Services;

public sealed record SimulatedPurchaseItem(
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    bool IsEligible)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

public sealed record SimulatedPurchase(
    string Token,
    int CustomerId,
    IReadOnlyList<SimulatedPurchaseItem> Items,
    decimal EligibleAmount,
    decimal TotalAmount);

public sealed class SimulatedPurchaseStore(IMemoryCache cache)
{
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);
    private readonly object consumeLock = new();

    public SimulatedPurchase Create(int customerId, IReadOnlyList<Product> products)
    {
        var availableProducts = products
            .Where(product => product.QuantityInStock > 0)
            .ToList();

        if (availableProducts.Count == 0)
        {
            throw new ArgumentException("At least one in-stock product is required.", nameof(products));
        }

        if (availableProducts.Any(product => product.Price < 0))
        {
            throw new ArgumentException("Product prices cannot be negative.", nameof(products));
        }

        var itemCount = Random.Shared.Next(1, Math.Min(3, availableProducts.Count) + 1);
        var items = new List<SimulatedPurchaseItem>(itemCount);

        for (var index = 0; index < itemCount; index++)
        {
            var productIndex = Random.Shared.Next(availableProducts.Count);
            var product = availableProducts[productIndex];
            availableProducts.RemoveAt(productIndex);

            items.Add(new SimulatedPurchaseItem(
                string.IsNullOrWhiteSpace(product.Name) ? $"Product #{product.Id}" : product.Name,
                Random.Shared.Next(1, Math.Min(3, product.QuantityInStock) + 1),
                product.Price,
                product.IsEligible));
        }

        var token = Guid.NewGuid().ToString("N");
        var purchase = new SimulatedPurchase(
            token,
            customerId,
            items,
            items.Where(item => item.IsEligible).Sum(item => item.LineTotal),
            items.Sum(item => item.LineTotal));

        cache.Set(GetCacheKey(token), purchase, CacheLifetime);
        return purchase;
    }

    public bool TryGet(string? token, int customerId, out SimulatedPurchase? purchase)
    {
        purchase = null;
        if (!Guid.TryParseExact(token, "N", out _)
            || !cache.TryGetValue(GetCacheKey(token!), out SimulatedPurchase? cachedPurchase)
            || cachedPurchase is null
            || cachedPurchase.CustomerId != customerId)
        {
            return false;
        }

        purchase = cachedPurchase;
        return true;
    }

    public bool TryConsume(string? token, int customerId, out SimulatedPurchase? purchase)
    {
        lock (consumeLock)
        {
            if (!TryGet(token, customerId, out purchase))
            {
                return false;
            }

            cache.Remove(GetCacheKey(token!));
            return true;
        }
    }

    private static string GetCacheKey(string token) => $"simulated-purchase:{token}";
}
