namespace SteamWishlistWidget.Services.Abstractions;

/// <summary>Abre um endereço HTTPS no navegador padrão do sistema.</summary>
public interface IBrowserLauncher
{
    void Open(Uri url);
}
