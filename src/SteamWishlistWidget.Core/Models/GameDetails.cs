namespace SteamWishlistWidget.Models;

/// <summary>Complemento da oferta selecionada. Valores ausentes não indicam falta de suporte.</summary>
public sealed record GameDetails
{
    public bool IsPartial { get; init; }
    public string? Developer { get; init; }
    public string? ReleaseDate { get; init; }
    public string? Description { get; init; }
    public string? ControllerSupport { get; init; }
    public string? Platforms { get; init; }
    public string? Reviews { get; init; }
    public IReadOnlyList<string> Tags { get; init; } = [];
    public IReadOnlyList<string> Features { get; init; } = [];
    public string? Languages { get; init; }
    public IReadOnlyDictionary<string, string> Requirements { get; init; } = new Dictionary<string, string>();
    public IReadOnlyList<string> Images { get; init; } = [];
    public long? FinalCents { get; init; }
    public int? DiscountPct { get; init; }
    public DateTimeOffset? DiscountEndsAt { get; init; }
    public string? Savings { get; init; }
}
