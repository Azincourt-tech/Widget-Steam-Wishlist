using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using SteamWishlistWidget.Constants;
using SteamWishlistWidget.Models;

namespace SteamWishlistWidget.Services;

public sealed partial class SteamApiClient
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");
    private readonly Dictionary<(int, string, string), (DateTimeOffset Expires, GameDetails Value)> _details = [];

    public async Task<GameDetails> GetGameDetailsAsync(int appId, string language, string countryCode,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(appId);
        if (!AppSettings.Languages.Contains(language) || !AppSettings.IsValidCountryCode(countryCode))
            throw new ArgumentException("Idioma ou país da loja inválido.");

        var key = (appId, language, countryCode);
        lock (_details)
        {
            if (_details.TryGetValue(key, out var cached) && cached.Expires > DateTimeOffset.UtcNow)
                return cached.Value;
        }

        // Apenas o AppID e a localização da loja são enviados. A lista continua usando a consulta leve.
        var input = new
        {
            ids = new[] { new { appid = appId } },
            context = new { language, country_code = countryCode },
            data_request = new
            {
                include_assets = true, include_basic_info = true, include_reviews = true, include_release = true,
                include_categories = true, include_platforms = true, include_screenshots = true,
            },
        };
        var url = $"{SteamEndpoints.StoreItems}?input_json={Uri.EscapeDataString(JsonSerializer.Serialize(input))}";
        var storeUrl = $"{SteamEndpoints.AppDetails}?appids={appId}&l={language}&cc={countryCode}" +
            "&filters=basic,genres,categories,platforms,achievements,release_date,developers,price_overview";

        // A loja complementa GetItems com requisitos, idiomas e nomes de gêneros. Se uma fonte falhar,
        // ainda podemos mostrar os dados da outra sem bloquear o usuário por um segundo timeout.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        var responses = await Task.WhenAll(FetchDetailsAsync(url, timeout.Token), FetchDetailsAsync(storeUrl, timeout.Token));
        ct.ThrowIfCancellationRequested();
        var result = ParseGameDetails(appId, responses[0], responses[1]);
        ct.ThrowIfCancellationRequested();
        // Uma falha transitória de uma das fontes não deve bloquear a próxima tentativa.
        if (result.IsPartial)
            return result;

        lock (_details)
        {
            const int maxEntries = 32;
            if (_details.Count >= maxEntries)
                _details.Remove(_details.MinBy(entry => entry.Value.Expires).Key);
            _details[key] = (DateTimeOffset.UtcNow.AddMinutes(3), result);
        }
        return result;
    }

    private static async Task<JsonElement> FetchDetailsAsync(string url, CancellationToken ct)
    {
        try
        {
            var json = await Http.GetStringAsync(url, ct);
            return JsonSerializer.Deserialize<JsonElement>(json);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            // O chamador distingue cancelamento de uma resposta parcial.
            return default;
        }
    }

    internal static GameDetails ParseGameDetails(int appId, JsonElement browse, JsonElement store)
    {
        var item = ArrayOf(Field(browse, "response"), "store_items")
            .FirstOrDefault(i => Number(i, "appid") == appId && Number(i, "success") is null or 1);
        var entry = Field(store, appId.ToString(CultureInfo.InvariantCulture));
        var data = IsTrue(entry, "success") ? Field(entry, "data") : default;
        if (Number(data, "steam_appid") != appId)
            data = default;
        if (Text(item, "name") is null)
            item = default;
        if (Text(data, "name") is null)
            data = default;
        if (item.ValueKind == JsonValueKind.Undefined && data.ValueKind == JsonValueKind.Undefined)
            throw new InvalidOperationException("A Steam não retornou detalhes deste jogo.");

        var basic = Field(item, "basic_info");
        var release = Field(item, "release");
        var date = Timestamp(release, "steam_release_date");
        var controllers = ArrayOf(Field(item, "categories"), "controller_categoryids")
            .Where(v => v.ValueKind == JsonValueKind.Number)
            .Select(v => v.TryGetInt32(out var id) ? id : 0).ToArray();
        var systems = Field(item, "platforms");
        var fallbackSystems = Field(data, "platforms");
        var platforms = new List<string>();
        var requirements = new Dictionary<string, string>();
        foreach (var (name, platform, req) in new[]
        {
            ("Windows", "windows", "pc_requirements"),
            ("macOS", "mac", "mac_requirements"),
            ("Linux", "linux", "linux_requirements"),
        })
        {
            if (IsTrue(systems, platform == "linux" ? "steamos_linux" : platform) || IsTrue(fallbackSystems, platform))
                platforms.Add(name);

            if (PlainText(Text(Field(data, req), "minimum")) is { } minimum)
                requirements.Add(name, minimum);
        }

        var price = Field(item, "best_purchase_option");
        return new GameDetails
        {
            IsPartial = item.ValueKind == JsonValueKind.Undefined || data.ValueKind == JsonValueKind.Undefined,
            Description = PlainText(Text(basic, "short_description") ?? Text(data, "short_description")),
            Developer = Text(ArrayOf(basic, "developers").FirstOrDefault(), "name")
                ?? ArrayOf(data, "developers").Where(v => v.ValueKind == JsonValueKind.String)
                    .Select(v => v.GetString()).FirstOrDefault(),
            ReleaseDate = Text(Field(data, "release_date"), "date") ?? date?.ToString("dd MMM yyyy", PtBr),
            ControllerSupport = Text(data, "controller_support") switch
            {
                "full" => "Suporte total a controle",
                "partial" => "Suporte parcial a controle",
                _ when controllers.Contains(28) => "Suporte total a controle",
                _ when controllers.Contains(18) => "Suporte parcial a controle",
                _ => null,
            },
            Platforms = platforms.Count > 0 ? string.Join(" · ", platforms) : null,
            Reviews = FormatReviews(Field(Field(item, "reviews"), "summary_filtered")),
            Tags = ArrayOf(data, "genres").Select(g => Text(g, "description")).OfType<string>().Distinct().Take(5).ToArray(),
            Features = Features(data),
            Languages = PlainText(Text(data, "supported_languages")?.Split("<br", 2)[0].Replace("*", "")),
            Requirements = requirements,
            Images = Gallery(item, data),
            FinalCents = long.TryParse(Text(price, "final_price_in_cents"), out var final) && final >= 0 ? final : null,
            DiscountPct = Number(price, "discount_pct") is >= 0 and <= 100 and var pct ? pct : null,
            DiscountEndsAt = Number(price, "discount_pct") > 0
                ? ArrayOf(price, "active_discounts").Select(v => Timestamp(v, "discount_end_date")).Min()
                : null,
            Savings = FormatSavings(price, Field(data, "price_overview")),
        };
    }

    private static IReadOnlyList<string> Gallery(JsonElement item, JsonElement data)
    {
        var images = new List<string>();
        var assets = Field(item, "assets");
        if (Text(assets, "asset_url_format") is { } format && Text(assets, "header") is { } file)
            Add(SteamEndpoints.AssetBase + format.Replace("${FILENAME}", file));
        if (images.Count == 0)
            Add(Text(data, "header_image"));

        // Só imagens para todas as idades. Evita baixar versões em resolução integral.
        foreach (var shot in ArrayOf(Field(item, "screenshots"), "all_ages_screenshots").Take(5))
        {
            if (Text(shot, "filename") is { } path)
                Add(SteamEndpoints.AssetBase + path.Replace(".jpg", ".600x338.jpg", StringComparison.OrdinalIgnoreCase));
        }
        return images;

        void Add(string? url)
        {
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
                && uri.IsDefaultPort && uri.UserInfo.Length == 0 && SteamEndpoints.TrustedImageHosts.Contains(uri.Host)
                && !images.Contains(uri.AbsoluteUri))
                images.Add(uri.AbsoluteUri);
        }
    }

    private static IReadOnlyList<string> Features(JsonElement data)
    {
        var features = new List<string>();
        foreach (var category in ArrayOf(data, "categories"))
        {
            if (Number(category, "id") is 18 or 28 || Text(category, "description") is not { } label)
                continue;
            if (Number(category, "id") == 22 && Number(Field(data, "achievements"), "total") is > 0 and var count)
                label = $"{count} {label}";
            features.Add(label);
        }
        return features.Distinct().Take(20).ToArray();
    }

    private static string? FormatReviews(JsonElement reviews)
    {
        var count = Number(reviews, "review_count");
        var percent = Number(reviews, "percent_positive");
        return count is > 0 && percent is >= 0 and <= 100
            ? $"{percent}% positivas · {count.Value.ToString("N0", PtBr)} avaliações"
            : null;
    }

    private static string? FormatSavings(JsonElement price, JsonElement overview)
    {
        if (Number(overview, "initial") is not int initial || Number(overview, "final") is not int final
            || initial <= final || final < 0 || Number(price, "discount_pct") is not (> 0 and <= 100)
            || !int.TryParse(Text(price, "final_price_in_cents"), out var listedFinal) || listedFinal != final
            || !int.TryParse(Text(price, "original_price_in_cents"), out var listedInitial) || listedInitial != initial)
            return null;

        var culture = Text(overview, "currency") switch
        {
            "BRL" => PtBr,
            "USD" => CultureInfo.GetCultureInfo("en-US"),
            "EUR" => CultureInfo.GetCultureInfo("pt-PT"),
            _ => null,
        };
        return culture is null ? null : ((initial - final) / 100m).ToString("C2", culture);
    }

    private static DateTimeOffset? Timestamp(JsonElement parent, string field) =>
        Field(parent, field) is { ValueKind: JsonValueKind.Number } value
        && value.TryGetInt64(out var seconds) && seconds is > 0 and <= 253402300799
            ? DateTimeOffset.FromUnixTimeSeconds(seconds) : null;

    private static JsonElement Field(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var value) ? value : default;

    private static string? Text(JsonElement parent, string name) =>
        Field(parent, name) is { ValueKind: JsonValueKind.String } value && !string.IsNullOrWhiteSpace(value.GetString())
            ? value.GetString() : null;

    private static bool IsTrue(JsonElement parent, string name) => Field(parent, name).ValueKind == JsonValueKind.True;

    private static int? Number(JsonElement parent, string name) =>
        Field(parent, name) is { ValueKind: JsonValueKind.Number } value && value.TryGetInt32(out var n) ? n : null;

    private static IEnumerable<JsonElement> ArrayOf(JsonElement parent, string name) =>
        Field(parent, name) is { ValueKind: JsonValueKind.Array } value ? value.EnumerateArray() : [];

    private static string? PlainText(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return null;

        var text = LineBreaks().Replace(html, "\n");
        text = WebUtility.HtmlDecode(HtmlTags().Replace(text, ""));
        text = string.Join('\n', text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        return text.Length == 0 ? null : text;
    }

    [GeneratedRegex(@"<(?:br\b[^>]*|/li|/p)>", RegexOptions.IgnoreCase | RegexOptions.NonBacktracking)]
    private static partial Regex LineBreaks();

    [GeneratedRegex(@"<[^>]*>", RegexOptions.NonBacktracking)]
    private static partial Regex HtmlTags();
}
