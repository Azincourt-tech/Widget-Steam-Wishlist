using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SteamWishlistWidget.Models;
using SteamWishlistWidget.Services.Abstractions;

namespace SteamWishlistWidget.ViewModels;

/// <summary>A oferta da lista continua acessível mesmo se a consulta dos detalhes falhar.</summary>
public sealed partial class GameDetailsViewModel(
    GameDeal deal, string language, string countryCode, ISteamApiClient steam, IStoreLauncher launcher)
    : ObservableObject
{
    public GameDeal Deal { get; } = deal;
    public string Language { get; } = language;
    public string CountryCode { get; } = countryCode;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDetails), nameof(Byline), nameof(OfferNote), nameof(HasOfferNote))]
    private GameDetails? _details;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentImage), nameof(HasGallery), nameof(ImageCounter))]
    private IReadOnlyList<string> _images = deal.ImageUrl is { } cover ? [cover] : [];

    private int _selectedImageIndex;
    public int SelectedImageIndex
    {
        get => _selectedImageIndex;
        set
        {
            if (value < 0 || value >= Images.Count || !SetProperty(ref _selectedImageIndex, value))
                return;

            OnPropertyChanged(nameof(CurrentImage));
            OnPropertyChanged(nameof(ImageCounter));
        }
    }

    public bool HasDetails => Details is not null;
    public bool HasError => ErrorMessage is not null;
    public bool HasGallery => Images.Count > 1;
    public string? CurrentImage => Images.ElementAtOrDefault(SelectedImageIndex);
    public string ImageCounter => Images.Count == 0 ? "" : $"{SelectedImageIndex + 1} / {Images.Count}";
    public string Byline => string.Join(" · ", new[] { Details?.Developer, Details?.ReleaseDate }
        .Where(s => !string.IsNullOrWhiteSpace(s)));

    public bool HasOfferNote => OfferNote.Length > 0;
    public string OfferNote
    {
        get
        {
            if (Details is null)
                return "";

            if ((Details.FinalCents is long price && price != Deal.FinalCents) ||
                (Details.DiscountPct is int discount && discount != Deal.DiscountPct) ||
                Details.DiscountEndsAt <= DateTimeOffset.Now)
                return "Oferta alterada. Confira o preço na Steam.";

            if (!Deal.IsDiscounted || Details.FinalCents is null || Details.DiscountPct is null)
                return "";

            var savings = Details.Savings is { Length: > 0 } amount ? $"Economize {amount}" : null;
            var end = Details.DiscountEndsAt?.ToLocalTime().ToString("'Até' dd/MM 'às' HH:mm");
            return string.Join(" · ", new[] { savings, end }.Where(s => s is not null));
        }
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await steam.GetGameDetailsAsync(Deal.AppId, Language, CountryCode, ct);
            ct.ThrowIfCancellationRequested();
            SelectedImageIndex = 0;
            if (result.Images.Count > 0)
                Images = result.Images;

            Details = result;
            if (result.IsPartial)
                ErrorMessage = "A Steam respondeu parcialmente. Alguns dados não foram carregados.";
        }
        catch (Exception) when (ct.IsCancellationRequested)
        {
            // A janela já foi fechada.
        }
        catch (Exception)
        {
            ErrorMessage = "Não foi possível carregar os detalhes. Tente novamente ou abra o jogo na Steam.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void PreviousImage()
    {
        if (HasGallery)
            SelectedImageIndex = SelectedImageIndex == 0 ? Images.Count - 1 : SelectedImageIndex - 1;
    }

    [RelayCommand]
    private void NextImage()
    {
        if (HasGallery)
            SelectedImageIndex = (SelectedImageIndex + 1) % Images.Count;
    }

    [RelayCommand]
    private void OpenStore() => launcher.OpenApp(Deal.AppId);
}
