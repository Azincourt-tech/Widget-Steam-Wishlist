using System.Globalization;
using SteamWishlistWidget.Constants;
using SteamWishlistWidget.Services.Abstractions;

namespace SteamWishlistWidget.Services;

/// <summary>
/// Abre a página do jogo na loja. A URL é montada aqui a partir do AppID numérico,
/// nunca de texto vindo da internet, então só abre endereços da própria Steam.
/// </summary>
public sealed class StoreLauncher(IBrowserLauncher browser) : IStoreLauncher
{
    public void OpenApp(int appId)
    {
        if (appId <= 0)
            return;

        var url = string.Format(CultureInfo.InvariantCulture, SteamEndpoints.StoreApp, appId);
        browser.Open(new Uri(url, UriKind.Absolute));
    }
}
