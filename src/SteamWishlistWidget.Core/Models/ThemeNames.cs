namespace SteamWishlistWidget.Models;

public static class ThemeNames
{
    public const string Glass = "Glass";
    public const string Dark = "Dark";
    public const string Light = "Light";

    public const string Cyberpunk = "Cyberpunk";
    public const string BaldursGate = "BaldursGate";
    public const string GtaVI = "GtaVI";

    public static string Normalize(string? theme) => theme is Dark or Light or Cyberpunk or BaldursGate or GtaVI ? theme : Glass;
}
