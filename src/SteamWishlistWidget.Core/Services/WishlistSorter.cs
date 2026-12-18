using SteamWishlistWidget.Models;

namespace SteamWishlistWidget.Services;

public static class WishlistSorter
{
    /// <summary>
    /// Promoções primeiro (maior desconto antes), depois do mais barato ao mais caro.
    /// </summary>
    public static List<GameDeal> Sort(IEnumerable<GameDeal> deals, bool onlyDiscounted, long? maxPriceCents = null)
    {
        if (onlyDiscounted)
            deals = deals.Where(d => d.IsDiscounted);
        if (maxPriceCents is long limit)
            deals = deals.Where(d => d.FinalCents >= 0 && d.FinalCents <= limit);

        return deals
            .OrderByDescending(d => d.IsDiscounted)
            .ThenByDescending(d => d.DiscountPct)
            .ThenBy(d => Math.Max(0, d.FinalCents))
            .ThenBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
}
