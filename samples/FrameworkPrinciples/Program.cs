using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Theme;
using Avalonia;

namespace FrameworkPrinciples;

public static class Program
{
    [STAThread]
    public static void Main(string[] args) => ConfigureAtomUI(
            AppBuilder.Configure<App>().UseAtomUIPlatformDetect().WithAtomUIDefaultOptions())
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder ConfigureAtomUI(AppBuilder builder) => builder.UseAtomUI(atom =>
    {
        atom.UseDesktopControls();
        atom.UseAntDesign(language => language.AddDesktopControls());
        atom.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light));
    });
}
