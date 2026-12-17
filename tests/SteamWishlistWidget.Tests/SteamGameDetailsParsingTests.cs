using System.Text.Json;
using SteamWishlistWidget.Services;

namespace SteamWishlistWidget.Tests;

public class SteamGameDetailsParsingTests
{
    private static JsonElement Json(string value) => JsonSerializer.Deserialize<JsonElement>(value);

    private const string Browse = """
        {"response":{"store_items":[{
          "appid":42, "name":"Aventura", "success":1,
          "assets":{"asset_url_format":"steam/apps/42/${FILENAME}?t=1","header":"header.jpg"},
          "screenshots":{"all_ages_screenshots":[{"filename":"steam/apps/42/ss_a.jpg?t=2"}],
                         "mature_content_screenshots":[{"filename":"steam/apps/42/ss_b.jpg"}]},
          "basic_info":{"developers":[{"name":"Estúdio"}],"short_description":"Uma aventura &amp; mistério."},
          "reviews":{"summary_filtered":{"review_count":1500,"percent_positive":93}},
          "categories":{"controller_categoryids":[28]},
          "platforms":{"windows":true,"mac":false,"steamos_linux":true},
          "best_purchase_option":{"final_price_in_cents":"750","original_price_in_cents":"1000","discount_pct":25,
            "active_discounts":[{"discount_end_date":1900000000},{"discount_end_date":1850000000}]}
        }]}}
        """;

    private const string Store = """
        {"42":{"success":true,"data":{
          "steam_appid":42,"name":"Aventura","developers":["Estúdio"],
          "release_date":{"date":"4/jul./2024"},
          "genres":[{"description":"RPG"},{"description":"RPG"}],
          "categories":[{"id":22,"description":"Conquistas Steam"},{"id":28,"description":"Controle"}],
          "achievements":{"total":12},
          "supported_languages":"Português<strong>*</strong>, Inglês<br><strong>*</strong>Áudio",
          "price_overview":{"currency":"BRL","initial":1000,"final":750},
          "pc_requirements":{"minimum":"<strong>Mínimos:</strong><br><ul><li>RAM: 2 GB</li><li>Disco: 3 GB</li></ul>"},
          "mac_requirements":[],"linux_requirements":{}
        }}}
        """;

    [Fact]
    public void ParseGameDetails_JoinsMatchingSources_AndConvertsHtmlToPlainText()
    {
        var details = SteamApiClient.ParseGameDetails(42, Json(Browse), Json(Store));

        Assert.False(details.IsPartial);
        Assert.Equal("Uma aventura & mistério.", details.Description);
        Assert.Equal("Estúdio", details.Developer);
        Assert.Equal("4/jul./2024", details.ReleaseDate);
        Assert.Equal("Suporte total a controle", details.ControllerSupport);
        Assert.Equal("Windows · Linux", details.Platforms);
        Assert.Equal("93% positivas · 1.500 avaliações", details.Reviews);
        Assert.Equal(["RPG"], details.Tags);
        Assert.Equal(["12 Conquistas Steam"], details.Features);
        Assert.Equal("Português, Inglês", details.Languages);
        Assert.Equal("Mínimos:\nRAM: 2 GB\nDisco: 3 GB", Assert.Single(details.Requirements).Value);
        Assert.Equal(750L, details.FinalCents);
        Assert.Equal(25, details.DiscountPct);
        Assert.Equal(1850000000L, details.DiscountEndsAt?.ToUnixTimeSeconds());
        Assert.Contains("2,50", details.Savings);
        Assert.Equal([
            "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/42/header.jpg?t=1",
            "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/42/ss_a.600x338.jpg?t=2"
        ], details.Images);
    }

    [Fact]
    public void ParseGameDetails_SupplementUnavailable_PreservesMainDetailsWithoutInventingSavings()
    {
        var details = SteamApiClient.ParseGameDetails(42, Json(Browse), default);

        Assert.True(details.IsPartial);
        Assert.Null(details.Savings);
        Assert.Empty(details.Requirements);
        Assert.Equal("Windows · Linux", details.Platforms);
        Assert.NotNull(details.Reviews);
    }

    [Theory]
    [InlineData("http://shared.akamai.steamstatic.com/capa.jpg")]
    [InlineData("https://shared.akamai.steamstatic.com.example.org/capa.jpg")]
    [InlineData("https://example.org@shared.akamai.steamstatic.com/capa.jpg")]
    [InlineData("https://shared.akamai.steamstatic.com:8080/capa.jpg")]
    public void ParseGameDetails_FallbackRejectsUntrustedHeaderAndPreservesUnknownSupport(string url)
    {
        var store = Json(Store.Replace("\"name\":", $"\"header_image\":\"{url}\",\"name\":"));
        var details = SteamApiClient.ParseGameDetails(42, default, store);

        Assert.Equal("Estúdio", details.Developer);
        Assert.Empty(details.Images);
        Assert.Null(details.Reviews);
        Assert.Null(details.Platforms);
        Assert.Null(details.Savings);
    }

    [Fact]
    public void ParseGameDetails_IgnoresMismatchingGame_AndInvalidOptionalFields()
    {
        var browse = Json("""
            {"response":{"store_items":[null,{"appid":42,"name":"Exemplo","platforms":false,
                "categories":{"controller_categoryids":[18]},"basic_info":[],
                "reviews":{"summary_filtered":{"percent_positive":150,"review_count":5}},
                "best_purchase_option":{"discount_pct":50,"active_discounts":[{"discount_end_date":9999999999999}]}
            }]}}
            """);
        var details = SteamApiClient.ParseGameDetails(42, browse, Json(Store.Replace("\"steam_appid\":42", "\"steam_appid\":99")));

        Assert.Null(details.DiscountEndsAt);
        Assert.Null(details.Reviews);
        Assert.Null(details.Developer);
        Assert.Empty(details.Requirements);
        Assert.Equal("Suporte parcial a controle", details.ControllerSupport);
    }

    [Fact]
    public void ParseGameDetails_DifferentOffer_DoesNotMixDiscounts()
    {
        var details = SteamApiClient.ParseGameDetails(42, Json(Browse), Json(Store.Replace("750", "700")));
        Assert.Null(details.Savings);
    }

    [Theory]
    [InlineData("{}", "{}")]
    [InlineData("""{"response":{"store_items":[{"appid":42,"success":2,"name":"Erro"}]}}""", """{"42":{"success":false}}""")]
    [InlineData("""{"response":{"store_items":[{"appid":99,"name":"Outro"}]}}""", "null")]
    public void ParseGameDetails_RejectsUnavailableOrUnrelatedSources(string browse, string store)
    {
        Assert.Throws<InvalidOperationException>(() => SteamApiClient.ParseGameDetails(42, Json(browse), Json(store)));
    }

    [Fact]
    public async Task GetGameDetailsAsync_CancelledBeforeRequest_DoesNotHitSteam()
    {
        var client = new SteamApiClient();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.GetGameDetailsAsync(42, "brazilian", "BR", new CancellationToken(canceled: true)));
    }
}
