using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;

namespace SteamWishlistWidget.Views;

internal static class DialogLayout
{
    private const double WideWidth = 836;
    private const double ScreenInset = 16;

    public static void TrackScreen(Window window, Action<Screen> applyLayout)
    {
        (PixelRect Area, double Scaling)? previous = null;

        void Update(Screen? screen)
        {
            if (screen is null || previous == (screen.WorkingArea, screen.Scaling))
                return;

            previous = (screen.WorkingArea, screen.Scaling);
            applyLayout(screen);
        }

        void Refresh(object? sender, EventArgs args) => Update(window.Screens.ScreenFromWindow(window));

        // Dimensione antes da centralização e acompanhe mudanças da área útil e da escala.
        Update(window.Screens.Primary);
        window.Opened += (_, _) =>
        {
            window.SizeChanged += KeepActionsVisible;
            window.PositionChanged += Refresh;
            window.ScalingChanged += Refresh;
            window.Screens.Changed += Refresh;
            Update(window.Screens.ScreenFromWindow(window));
        };
        window.Closed += (_, _) =>
        {
            window.SizeChanged -= KeepActionsVisible;
            window.PositionChanged -= Refresh;
            window.ScalingChanged -= Refresh;
            window.Screens.Changed -= Refresh;
        };
    }

    private static void KeepActionsVisible(object? sender, SizeChangedEventArgs e)
    {
        if (sender is not Window window ||
            (e.NewSize.Height <= e.PreviousSize.Height && e.NewSize.Width <= e.PreviousSize.Width) ||
            window.Screens.ScreenFromWindow(window) is not { } screen)
            return;

        // Ao expandir um grupo ou trocar de formato, mova só o necessário para caber na tela.
        var area = screen.WorkingArea;
        var lastLeft = area.Right - (int)Math.Ceiling(e.NewSize.Width * screen.Scaling);
        var lastTop = area.Bottom - (int)Math.Ceiling(e.NewSize.Height * screen.Scaling);
        var position = new PixelPoint(
            Math.Clamp(window.Position.X, area.X, Math.Max(area.X, lastLeft)),
            Math.Clamp(window.Position.Y, area.Y, Math.Max(area.Y, lastTop)));
        if (position != window.Position)
            window.Position = position;
    }

    // As duas janelas mantêm os mesmos controles e a ordem de foco ao empilhar as colunas.
    public static bool Arrange(Window window, Screen screen, double compactWidth, Control first, Control second)
    {
        window.MaxWidth = Math.Max(1, screen.WorkingArea.Width / screen.Scaling - ScreenInset);
        window.MaxHeight = Math.Max(1, screen.WorkingArea.Height / screen.Scaling - ScreenInset);
        var wide = window.MaxWidth >= WideWidth;
        window.Width = wide ? WideWidth : compactWidth;

        Grid.SetColumnSpan(first, wide ? 1 : 2);
        Grid.SetColumnSpan(second, wide ? 1 : 2);
        Grid.SetColumn(second, wide ? 1 : 0);
        Grid.SetRow(second, wide ? 0 : 1);
        return wide;
    }
}
