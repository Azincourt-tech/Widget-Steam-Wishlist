using SteamWishlistWidget.Services;
using SteamWishlistWidget.Tests.Fakes;

namespace SteamWishlistWidget.Tests;

public sealed class StoreLauncherTests
{
    [Theory]
    [InlineData(1, "https://store.steampowered.com/app/1")]
    [InlineData(12345, "https://store.steampowered.com/app/12345")]
    [InlineData(int.MaxValue, "https://store.steampowered.com/app/2147483647")]
    public void OpenApp_WithPositiveId_OpensExactSteamUrl(int appId, string expected)
    {
        var browser = new FakeBrowserLauncher();
        var launcher = new StoreLauncher(browser);

        launcher.OpenApp(appId);

        var url = Assert.Single(browser.Opened);
        Assert.True(url.IsAbsoluteUri);
        Assert.Equal(Uri.UriSchemeHttps, url.Scheme);
        Assert.Equal(expected, url.AbsoluteUri);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void OpenApp_WithInvalidId_DoesNotOpenBrowser(int appId)
    {
        var browser = new FakeBrowserLauncher();
        var launcher = new StoreLauncher(browser);

        launcher.OpenApp(appId);

        Assert.Empty(browser.Opened);
    }
}
