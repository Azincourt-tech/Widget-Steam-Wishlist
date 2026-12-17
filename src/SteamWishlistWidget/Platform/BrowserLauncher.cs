using System.ComponentModel;
using System.Diagnostics;
using SteamWishlistWidget.Services;
using SteamWishlistWidget.Services.Abstractions;

namespace SteamWishlistWidget.Platform;

/// <summary>Entrega ao sistema a abertura de páginas no navegador padrão.</summary>
public sealed class BrowserLauncher : IBrowserLauncher
{
    public void Open(Uri url)
    {
        if (!url.IsAbsoluteUri || url.Scheme != Uri.UriSchemeHttps || url.Host.Length == 0 ||
            !url.IsDefaultPort || url.UserInfo.Length != 0)
            throw new ArgumentException("É necessário um endereço HTTPS sem credenciais na porta padrão.", nameof(url));

        try
        {
            using var process = Process.Start(new ProcessStartInfo(url.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Win32Exception)
        {
            // O sistema pode estar sem navegador associado. Não registre a URL.
            ErrorLog.Write("O sistema não conseguiu abrir o navegador padrão.");
        }
    }
}
