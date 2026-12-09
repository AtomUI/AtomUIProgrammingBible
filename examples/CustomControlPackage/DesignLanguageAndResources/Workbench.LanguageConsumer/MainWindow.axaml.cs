using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Localization;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Interactivity;
using Workbench.Consumer;

namespace Workbench.LanguageConsumer;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new DraftViewModel();
    }

    private async void OnAntDesign(object? sender, RoutedEventArgs e) => await SelectThemeAsync(App.BaseTheme);

    private async void OnHarbor(object? sender, RoutedEventArgs e) => await SelectThemeAsync(App.HarborDefault);

    private async void OnCedar(object? sender, RoutedEventArgs e) => await SelectThemeAsync(App.CedarCompact);

    private void OnEnglish(object? sender, RoutedEventArgs e) =>
        Application.Current!.GetLanguageManager()!.ChangeLanguage(LanguageTags.EnUS);

    private void OnChinese(object? sender, RoutedEventArgs e) =>
        Application.Current!.GetLanguageManager()!.ChangeLanguage(LanguageTags.ZhCN);

    private async Task SelectThemeAsync(ThemeSelection selection)
    {
        var result = await Application.Current!.GetThemeManager()!.ApplyAsync(selection);
        if (result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp)
        {
            ThemeStatus.Text = result.State?.ThemeId;
        }
        else if (result.Status == ThemeTransitionStatus.Failed)
        {
            ThemeStatus.Text = result.Exception?.Message ?? "Theme change failed.";
        }
    }
}
