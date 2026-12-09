using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Theme;
using Avalonia;

namespace ShippingChecklist;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args) =>
        AppBuilder.Configure<App>()
                  .UseAtomUIPlatformDetect()
                  .WithAtomUIDefaultOptions()
                  .UseAtomUI(builder =>
                  {
                      builder.UseDesktopControls();
                      builder.UseDesktopDataGrid();
                      builder.UseAntDesign(ant => ant.AddDesktopControls().AddDesktopDataGrid());
                      builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>()
                                                             .WithAppearance(ThemeAppearance.Light));
                  })
                  .StartWithClassicDesktopLifetime(args);
}
