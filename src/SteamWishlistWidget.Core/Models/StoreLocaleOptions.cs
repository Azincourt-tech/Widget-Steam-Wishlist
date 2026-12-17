using System.Globalization;

namespace SteamWishlistWidget.Models;

public static class StoreLocaleOptions
{
    private static readonly StringComparer _labelComparer = StringComparer.Create(
        CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: false);

    // A loja usa os códigos longos do seletor público e da tabela Steamworks.
    // https://partner.steamgames.com/doc/store/localization/languages
    // Árabe consta na tabela com suporte a jogos, mas não aparece no seletor da loja.
    public static IReadOnlyList<KeyValuePair<string, string>> Languages { get; } = SortByLabel(
        new Dictionary<string, string>
        {
            ["german"] = "Alemão",
            ["bulgarian"] = "Búlgaro",
            ["schinese"] = "Chinês simplificado",
            ["tchinese"] = "Chinês tradicional",
            ["koreana"] = "Coreano",
            ["danish"] = "Dinamarquês",
            ["latam"] = "Espanhol (América Latina)",
            ["spanish"] = "Espanhol (Espanha)",
            ["finnish"] = "Finlandês",
            ["french"] = "Francês",
            ["greek"] = "Grego",
            ["dutch"] = "Holandês",
            ["hungarian"] = "Húngaro",
            ["indonesian"] = "Indonésio",
            ["english"] = "Inglês",
            ["italian"] = "Italiano",
            ["japanese"] = "Japonês",
            ["malay"] = "Malaio",
            ["norwegian"] = "Norueguês",
            ["polish"] = "Polonês",
            ["brazilian"] = "Português (Brasil)",
            ["portuguese"] = "Português (Portugal)",
            ["romanian"] = "Romeno",
            ["russian"] = "Russo",
            ["swedish"] = "Sueco",
            ["thai"] = "Tailandês",
            ["czech"] = "Tcheco",
            ["turkish"] = "Turco",
            ["ukrainian"] = "Ucraniano",
            ["vietnamese"] = "Vietnamita",
        });

    public static IReadOnlyList<KeyValuePair<string, string>> Countries(string currentCode)
    {
        var countries = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
            .Where(c => c.Name.Length > 0)
            .Select(c => new RegionInfo(c.Name))
            .Where(r => AppSettings.IsValidCountryCode(r.TwoLetterISORegionName))
            .DistinctBy(r => r.TwoLetterISORegionName)
            .ToDictionary(r => r.TwoLetterISORegionName, r => r.DisplayName);

        // A lista pública de países da Steam inclui regiões ausentes em algumas instalações do .NET.
        // https://store.steampowered.com/join/?l=brazilian
        countries.TryAdd("AQ", "Antártica");
        countries.TryAdd("BV", "Ilha Bouvet");
        countries.TryAdd("GS", "Ilhas Geórgia do Sul e Sandwich do Sul");
        countries.TryAdd("HM", "Ilhas Heard e McDonald");
        countries.TryAdd("XK", "Kosovo");
        countries.TryAdd("EH", "Saara Ocidental");
        countries.TryAdd("TF", "Terras Austrais e Antárticas Francesas");

        // Mantém selecionável um código salvo mesmo se o sistema não oferecer um nome para ele.
        if (AppSettings.IsValidCountryCode(currentCode))
            countries.TryAdd(currentCode, currentCode);

        return SortByLabel(countries.Select(country => KeyValuePair.Create(
            country.Key, country.Key == country.Value ? country.Key : $"{country.Value} ({country.Key})")));
    }

    private static IReadOnlyList<KeyValuePair<string, string>> SortByLabel(
        IEnumerable<KeyValuePair<string, string>> options) =>
        Array.AsReadOnly(options.OrderBy(option => option.Value, _labelComparer).ToArray());
}
