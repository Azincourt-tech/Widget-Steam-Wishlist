namespace SteamWishlistWidget.Models;

/// <summary>
/// Um jogo da lista de desejos com o preço atual na loja.
/// </summary>
public record GameDeal(
    int AppId,
    string Name,
    string FinalPrice,
    string? OriginalPrice,
    int DiscountPct,
    long FinalCents,
    string? ImageUrl)
{
    // Centavos ausentes ou inválidos na resposta da loja.
    public const long UnknownFinalCents = -1;

    public bool IsDiscounted => DiscountPct > 0;
    // Evita deixar o número de uma sequência sozinho na segunda linha.
    public string DisplayName
    {
        get
        {
            var space = Name.LastIndexOf(' ');
            return space > 0 && int.TryParse(Name.AsSpan(space + 1), out _)
                ? Name[..space] + "\u00A0" + Name[(space + 1)..]
                : Name;
        }
    }

    public string AccessibleName => IsDiscounted
        ? $"{Name}, {DiscountPct}% de desconto, {FinalPrice}"
        : $"{Name}, {FinalPrice}";
    public string DiscountText => $"-{DiscountPct}%";
}
