using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SteamWishlistWidget.Models;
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

        ConfigureStorePicker(LanguagePicker, StoreLocaleOptions.Languages,
            viewModel.Language, code => viewModel.Language = code);
        ConfigureStorePicker(CountryPicker, StoreLocaleOptions.Countries(viewModel.CountryCode),
            viewModel.CountryCode, code => viewModel.CountryCode = code);

        DialogLayout.TrackScreen(this, screen =>
            DialogLayout.Arrange(this, screen, 442, AccountColumn, OptionsColumn));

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

    private static void ConfigureStorePicker(ComboBox picker, IReadOnlyList<KeyValuePair<string, string>> options,
        string currentCode, Action<string> selectCode)
    {
        // A busca por teclado usa o nome exibido. O ViewModel recebe apenas o código da Steam.
        picker.ItemsSource = options.Select(option => option.Value).ToArray();
        picker.SelectedItem = options.FirstOrDefault(option => option.Key == currentCode).Value;
        picker.SelectionChanged += (_, _) =>
        {
            if (picker.SelectedIndex >= 0)
                selectCode(options[picker.SelectedIndex].Key);
        };
    }
}
