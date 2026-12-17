using System.IO;
using SteamWishlistWidget.Models;
using SteamWishlistWidget.Services;
using SteamWishlistWidget.Tests.Fakes;
using SteamWishlistWidget.ViewModels;

namespace SteamWishlistWidget.Tests;

public class StoreLocaleOptionsTests
{
    [Fact]
    public void EveryOfferedLanguageSurvivesNormalizationAndHasAUniqueCode()
    {
        var options = StoreLocaleOptions.Languages;
        Assert.Equal(options.Count, options.Select(option => option.Key).Distinct().Count());
        foreach (var option in options)
        {
            Assert.False(string.IsNullOrWhiteSpace(option.Value));
            Assert.Equal(option.Key, new AppSettings { Language = option.Key }.Normalize().Language);
        }
    }

    [Theory]
    [InlineData("brazilian")]
    [InlineData("english")]
    [InlineData("latam")]
    [InlineData("french")]
    [InlineData("german")]
    [InlineData("japanese")]
    [InlineData("portuguese")]
    [InlineData("spanish")]
    [InlineData("koreana")]
    [InlineData("schinese")]
    [InlineData("tchinese")]
    public void Language_IsAvailableAndSurvivesNormalization(string language)
    {
        Assert.Contains(StoreLocaleOptions.Languages, option => option.Key == language && !string.IsNullOrWhiteSpace(option.Value));
        var settings = new AppSettings { Language = language };
        settings.Normalize();
        Assert.Equal(language, settings.Language);
    }

    [Fact]
    public void Countries_IncludeCommonRegionsAndPreviouslySavedCode()
    {
        var countries = StoreLocaleOptions.Countries("ZZ");
        Assert.Contains(countries, option => option.Key == "BR");
        Assert.Contains(countries, option => option.Key == "US");
        Assert.Contains(countries, option => option.Key == "JP");
        Assert.Contains(countries, option => option.Key == "ZZ" && option.Value.Contains("ZZ"));
        Assert.Equal(countries.Count, countries.Select(option => option.Key).Distinct().Count());
    }

    [Theory]
    [InlineData("AQ")]
    [InlineData("BV")]
    [InlineData("GS")]
    [InlineData("HM")]
    [InlineData("EH")]
    [InlineData("TF")]
    [InlineData("XK")]
    public void Countries_IncludeRegionsWithoutSpecificSystemCulture(string code)
    {
        Assert.Contains(StoreLocaleOptions.Countries("BR"), option => option.Key == code && option.Value.Contains(code));
    }

    [Theory]
    [InlineData("brazilian", "BR")]
    [InlineData("english", "US")]
    [InlineData("latam", "AR")]
    [InlineData("japanese", "JP")]
    public void Store_ReloadsSavedLocale(string language, string country)
    {
        var folder = Path.Combine(Path.GetTempPath(), "SteamWishlistWidget.Tests", Guid.NewGuid().ToString("N"));
        try
        {
            var path = Path.Combine(folder, "config.json");
            var store = new SettingsStore(path, new FakeSecretProtector());
            store.Save(new AppSettings { Language = language, CountryCode = country });
            var restored = new SettingsStore(path, new FakeSecretProtector()).Load();
            Assert.Equal(language, restored.Language);
            Assert.Equal(country, restored.CountryCode);
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task Details_ForwardsSelectedLocale()
    {
        (string, string)? query = null;
        var steam = new FakeSteamApiClient();
        steam.Details = (_, language, country, _) =>
        {
            query = (language, country);
            return Task.FromResult(new GameDetails());
        };
        var vm = new GameDetailsViewModel(new GameDeal(42, "Jogo", "", "", 0, 0, ""), "japanese", "JP", steam, new FakeStoreLauncher());
        await vm.LoadCommand.ExecuteAsync(null);
        Assert.Equal(("japanese", "JP"), query);
    }

    [Fact]
    public async Task Settings_SaveAndCancelPreserveLocale()
    {
        var settings = new AppSettings { Language = "english", CountryCode = "US" };
        var store = new FakeSettingsStore();
        var vm = new SettingsViewModel(settings, new FakeSteamApiClient(), store, new FakeStartupRegistration(), new FakeThemeService());
        vm.Language = "japanese";
        vm.CountryCode = "jp";
        await vm.SaveCommand.ExecuteAsync(null);
        Assert.Equal("japanese", settings.Language);
        Assert.Equal("JP", settings.CountryCode);
        var reopened = new SettingsViewModel(settings, new FakeSteamApiClient(), store, new FakeStartupRegistration(), new FakeThemeService());
        reopened.Language = "french";
        reopened.CountryCode = "FR";
        reopened.CancelCommand.Execute(null);
        Assert.Equal("japanese", settings.Language);
        Assert.Equal("JP", settings.CountryCode);
    }
}
