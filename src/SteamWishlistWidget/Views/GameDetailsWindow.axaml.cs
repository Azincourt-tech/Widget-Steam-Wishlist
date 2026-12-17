using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SteamWishlistWidget.ViewModels;

namespace SteamWishlistWidget.Views;

/// <summary>Interações locais da galeria, abas e janela de detalhes.</summary>
public partial class GameDetailsWindow : Window
{
    public GameDetailsWindow() => InitializeComponent();

    public GameDetailsWindow(GameDetailsViewModel vm) : this()
    {
        DataContext = vm;
        if (Screens.Primary is { } screen)
            MaxHeight = Math.Max(1, screen.WorkingArea.Height / screen.Scaling - 12);

        vm.PropertyChanged += OnDetailsChanged;
        Opened += async (_, _) =>
        {
            if (Screens.ScreenFromWindow(this) is { } current)
                MaxHeight = Math.Max(1, current.WorkingArea.Height / current.Scaling - 12);

            await vm.LoadCommand.ExecuteAsync(null);
        };
        Closed += (_, _) =>
        {
            vm.PropertyChanged -= OnDetailsChanged;
            vm.LoadCommand.Cancel();
        };

        TitleBar.PointerPressed += OnPointerPressedForDrag;
        AddHandler(KeyDownEvent, OnWindowKeyDown, RoutingStrategies.Tunnel);
    }

    private void OnDetailsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(GameDetailsViewModel.Details) || sender is not GameDetailsViewModel vm)
            return;

        var systems = vm.Details?.Requirements.Keys.ToArray() ?? [];
        SystemPicker.ItemsSource = systems;
        SystemPicker.IsVisible = systems.Length > 1;
        SystemPicker.SelectedIndex = systems.Length > 0 ? 0 : -1;
        ShowRequirements();
    }

    private void OnSystemChanged(object? sender, SelectionChangedEventArgs e) => ShowRequirements();

    private void ShowRequirements()
    {
        if (DataContext is GameDetailsViewModel { Details: { } details }
            && SystemPicker.SelectedItem is string system
            && details.Requirements.TryGetValue(system, out var minimum))
        {
            RequirementsHeading.Text = $"Mínimos para {system}";
            Minimum.Text = minimum;
        }
        else
        {
            RequirementsHeading.Text = "Requisitos mínimos";
            Minimum.Text = "Requisitos indisponíveis para este jogo.";
        }
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && !SystemPicker.IsDropDownOpen)
        {
            e.Handled = true;
            Close();
        }
        else if (e.Key is Key.Left or Key.Right && e.KeyModifiers == KeyModifiers.None)
        {
            if (Sections.IsKeyboardFocusWithin)
            {
                RadioButton[] tabs = [Overview, Features, Requirements];
                var index = Array.FindIndex(tabs, tab => tab.IsKeyboardFocusWithin);
                var next = tabs[(index + (e.Key == Key.Left ? -1 : 1) + tabs.Length) % tabs.Length];
                next.IsChecked = true;
                next.Focus(NavigationMethod.Directional);
                e.Handled = true;
            }
            else if ((Gallery.IsKeyboardFocusWithin || Thumbnails.IsKeyboardFocusWithin)
                     && DataContext is GameDetailsViewModel { HasGallery: true } vm)
            {
                var command = e.Key == Key.Left ? vm.PreviousImageCommand : vm.NextImageCommand;
                if (command.CanExecute(null))
                    command.Execute(null);
                e.Handled = true;
            }
        }
    }

    private void OnPointerPressedForDrag(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        for (var node = e.Source as Visual; node is not null; node = node.GetVisualParent())
        {
            if (node is Button)
                return;
        }
        BeginMoveDrag(e);
    }

    private void CloseDetails(object? sender, RoutedEventArgs e) => Close();
}
