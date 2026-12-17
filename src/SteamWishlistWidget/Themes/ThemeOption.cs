using Avalonia.Media;
using SteamWishlistWidget.Models;

namespace SteamWishlistWidget.Themes;

/// <summary>Amostras fixas para comparar as paletas, mesmo quando outro tema está ativo.</summary>
public sealed record ThemeOption(string Id, string Label, IBrush Background, IBrush Primary, IBrush Secondary)
{
    public static IReadOnlyList<ThemeOption> All { get; } =
    [
        Create(ThemeNames.Dark, "Escuro", "#1C1C1E", "#F5F5F7", "#82BBFF"),
        Create(ThemeNames.Light, "Claro", "#FFFFFF", "#1C1C1E", "#005DB6"),
        Create(ThemeNames.Glass, "Vidro", "#57576B", "#FFFFFF", "#9BCEFF"),
        Create(ThemeNames.Cyberpunk, "Cyberpunk 2077", "#10121E", "#FCEE09", "#45EFFF"),
        Create(ThemeNames.BaldursGate, "Baldur’s Gate 3", "#211921", "#F0C580", "#D5ADFF"),
        Create(ThemeNames.GtaVI, "GTA VI", "#241734", "#FF9ACC", "#70F3ED"),
    ];

    private static ThemeOption Create(string id, string label, string background, string primary, string secondary) =>
        new(id, label, Brush.Parse(background), Brush.Parse(primary), Brush.Parse(secondary));

    public override string ToString() => Label;
}
