using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SteamWishlistWidget.Themes;
using SteamWishlistWidget.ViewModels;

namespace SteamWishlistWidget.Views;

/// <summary>
/// Só comportamento visual: arrastar pelas áreas livres e fechar com o resultado pedido pelo ViewModel.
/// </summary>
public partial class SettingsWindow : Window
{
    /// <summary>Usado pelo designer visual do Avalonia.</summary>
    public SettingsWindow() => InitializeComponent();

    public SettingsWindow(SettingsViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.CloseRequested += (_, saved) => Close(saved);
        ThemeList.SelectedItem = ThemeOption.All.Single(t => t.Id == viewModel.Theme);
        ThemeList.SelectionChanged += (_, _) =>
        {
            if (ThemeList.SelectedItem is ThemeOption option)
                viewModel.Theme = option.Id;
        };

        // O país define a região da consulta. A Steam pode usar outra moeda localmente.
        var countries = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
            .Where(c => c.Name.Length > 0)
            .Select(c => new RegionInfo(c.Name))
            .Where(r => r.TwoLetterISORegionName.Length == 2 && r.TwoLetterISORegionName.All(char.IsAsciiLetter))
            .DistinctBy(r => r.TwoLetterISORegionName)
            .ToDictionary(r => r.TwoLetterISORegionName, r => r.DisplayName);
        countries.TryAdd(viewModel.CountryCode, viewModel.CountryCode);
        var options = countries.OrderBy(c => c.Value).ToArray();
        CountryPicker.ItemsSource = options.Select(c => $"{c.Value} ({c.Key})").ToArray();
        CountryPicker.SelectedIndex = Array.FindIndex(options, c => c.Key == viewModel.CountryCode);
        CountryPicker.SelectionChanged += (_, _) =>
        {
            if (CountryPicker.SelectedIndex >= 0)
                viewModel.CountryCode = options[CountryPicker.SelectedIndex].Key;
        };

        if (Screens.Primary is { } screen)
            MaxHeight = screen.WorkingArea.Height / screen.Scaling - 16;

        AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                return;

            for (var node = e.Source as Visual; node is not null; node = node.GetVisualParent())
            {
                if (node is Button or TextBox or ScrollBar or ListBoxItem or ComboBox)
                    return;
            }
            BeginMoveDrag(e);
        }, RoutingStrategies.Bubble, handledEventsToo: true);
    }
}
