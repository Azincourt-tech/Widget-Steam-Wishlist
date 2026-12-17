using SteamWishlistWidget.Models;

namespace SteamWishlistWidget.Tests;

public class GameDealTests
{
    [Theory]
    [InlineData("Red Dead Redemption 2", "Red Dead Redemption\u00A02")]
    [InlineData("Hades", "Hades")]
    [InlineData("Stardew Valley", "Stardew Valley")]
    public void DisplayName_KeepsSequelNumberWithTitle(string name, string displayName)
    {
        var deal = new GameDeal(1, name, "R$ 20", "R$ 40", 50, 2000, null);

        Assert.Equal(displayName, deal.DisplayName);
        Assert.Equal($"{name}, 50% de desconto, R$ 20", deal.AccessibleName);
    }
}
