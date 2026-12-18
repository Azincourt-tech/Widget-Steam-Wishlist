using SteamWishlistWidget.Models;
using SteamWishlistWidget.Services;
using SteamWishlistWidget.Services.Demo;
using SteamWishlistWidget.Tests.Fakes;
using SteamWishlistWidget.ViewModels;

namespace SteamWishlistWidget.Tests;

public class MaxPriceTests
{
    private readonly FakeSettingsStore _store = new();
    private readonly AppSettings _settings = new() { MaxPriceCents = 1234 };

    private SettingsViewModel Open() =>
        new(_settings, new FakeSteamApiClient(), _store, new FakeStartupRegistration(), new FakeThemeService());

    [Theory]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("0", 0L)]
    [InlineData("50", 5000L)]
    [InlineData(" 49,9 ", 4990L)]
    [InlineData("49.99", 4999L)]
    [InlineData("92233720368547758,07", long.MaxValue)]
    public async Task Save_StoresExactCents(string input, long? expected)
    {
        var vm = Open();
        Assert.Equal("12,34", vm.MaxPriceInput);
        vm.MaxPriceInput = input;
        await vm.SaveCommand.ExecuteAsync(null);
        Assert.Null(vm.ErrorMessage);
        Assert.Equal(1, _store.SaveCount);
        Assert.Equal(expected, _store.LastSaved?.MaxPriceCents);
        Assert.Equal(expected, _settings.MaxPriceCents);
        await Open().SaveCommand.ExecuteAsync(null);
        Assert.Equal(expected, _settings.MaxPriceCents);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("0,001")]
    [InlineData("1.000,00")]
    [InlineData("1e3")]
    [InlineData("R$ 10")]
    [InlineData("92233720368547758,08")]
    [InlineData("999999999999999999999999999999999999999")]
    public async Task InvalidLimit_DoesNotSave(string input)
    {
        var vm = Open();
        vm.MaxPriceInput = input;
        await vm.SaveCommand.ExecuteAsync(null);
        Assert.False(string.IsNullOrWhiteSpace(vm.ErrorMessage));
        Assert.Equal(0, _store.SaveCount);
        Assert.Equal(1234L, _settings.MaxPriceCents);
    }

    [Fact]
    public async Task CountryChange_ClearsDraftOnlyUntilSaved()
    {
        var vm = Open();
        vm.Language = "english";
        Assert.Equal("12,34", vm.MaxPriceInput);
        vm.CountryCode = "US";
        Assert.Empty(vm.MaxPriceInput);
        Assert.Contains("US", vm.MaxPriceHint);
        vm.CancelCommand.Execute(null);
        Assert.Equal("BR", _settings.CountryCode);
        Assert.Equal(1234L, _settings.MaxPriceCents);
        vm = Open();
        vm.CountryCode = "US";
        await vm.SaveCommand.ExecuteAsync(null);
        Assert.Null(_settings.MaxPriceCents);
        Assert.Equal("US", _settings.CountryCode);
    }

    [Fact]
    public void Filter_UsesInclusiveFinalPrice_AndPreservesDiscountOrder()
    {
        GameDeal[] deals =
        [
            new(1, "A", "10,00", null, 0, 1000, null),
            new(2, "B", "50,00", "100,00", 50, 5000, null),
            new(3, "C", "50,01", "200,04", 75, 5001, null),
            new(4, "D", "20,00", "25,00", 20, 2000, null),
        ];
        Assert.Equal([2, 4, 1], WishlistSorter.Sort(deals, false, 5000).Select(d => d.AppId));
        Assert.Equal([2, 4], WishlistSorter.Sort(deals, true, 5000).Select(d => d.AppId));
        Assert.Equal(4, WishlistSorter.Sort(deals, false, null).Count);
    }

    [Fact]
    public void InvalidOrMissingCents_AreNotFree()
    {
        const string json = """
            {"response":{"store_items":[
              {"appid":1,"best_purchase_option":{"formatted_final_price":"10"}},
              {"appid":2,"best_purchase_option":{"formatted_final_price":"10","final_price_in_cents":"?"}},
              {"appid":3,"best_purchase_option":{"formatted_final_price":"10","final_price_in_cents":"-1"}},
              {"appid":4,"best_purchase_option":{"formatted_final_price":"0","final_price_in_cents":"0"}}
            ]}}
            """;
        var deals = SteamApiClient.ParseStoreItems(json);
        Assert.Equal(4, Assert.Single(WishlistSorter.Sort(deals, false, 0)).AppId);
    }

    [Fact]
    public async Task Demo_CombinesFilters()
    {
        var client = new DemoSteamApiClient();
        var deals = await client.GetWishlistDealsAsync(new AppSettings { OnlyDiscounted = true, MaxPriceCents = 5000 });
        Assert.NotEmpty(deals);
        Assert.All(deals, deal =>
        {
            Assert.True(deal.IsDiscounted);
            Assert.InRange(deal.FinalCents, 0L, 5000L);
        });
    }
}
