using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Fonts.AlibabaSans;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace OtpEntryWorkbench;

public static class Program
{
    [STAThread]
    public static void Main(string[] args) => ConfigureAtomUI(
            AppBuilder.Configure<App>().UseAtomUIPlatformDetect().WithAtomUIDefaultOptions())
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder ConfigureAtomUI(AppBuilder builder) => builder
        .WithFontAlibabaSans()
        .UseAtomUI(atom =>
        {
            atom.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);
            atom.UseDesktopControls();
            atom.UseAntDesign(language => language.AddDesktopControls());
            atom.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light));
        });
}

public sealed partial class App : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
