using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using SteamWishlistWidget.Models;
using SteamWishlistWidget.Services.Abstractions;
using SteamWishlistWidget.ViewModels;

namespace SteamWishlistWidget.Views;

/// <summary>
/// Abre as janelas pedidas pelos ViewModels, que assim não dependem das telas.
/// </summary>
public sealed class DialogService(
    ISteamApiClient steam,
    ISettingsStore store,
    IStartupRegistration startup,
    IThemeService themes,
    IStoreLauncher launcher) : IDialogService
{
    private GameDetailsWindow? _details;

    public void ShowGameDetails(GameDeal deal, string language, string countryCode)
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime { MainWindow: { } owner })
            return;

        if (_details?.DataContext is GameDetailsViewModel current &&
            current.Deal == deal && current.Language == language && current.CountryCode == countryCode)
        {
            _details.Activate();
            return;
        }

        _details?.Close();
        var window = new GameDetailsWindow(new GameDetailsViewModel(deal, language, countryCode, steam, launcher));
        _details = window;
        window.Closed += (_, _) =>
        {
            if (_details == window)
                _details = null;
        };
        window.Show(owner);
    }

    public async Task<bool> ShowSettingsAsync(AppSettings settings)
    {
        var viewModel = new SettingsViewModel(settings, steam, store, startup, themes);
        var window = new SettingsWindow(viewModel);

        var owner = (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        return owner is null ? false : await window.ShowDialog<bool>(owner);
    }
}
