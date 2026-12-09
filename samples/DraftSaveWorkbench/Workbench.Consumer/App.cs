using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Workbench.Extensions.Controls;
using Workbench.Extensions.Controls.Themes.AntDesign;

namespace Workbench.Consumer;

public sealed partial class App : Application
{
    public static void ConfigureAtomUI(IAtomUIBuilder builder)
    {
        builder.UseDesktopControls();
        builder.UseWorkbenchControls();
        builder.UseAntDesign(language => language.AddDesktopControls().AddWorkbenchControls());
        builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithAppearance(ThemeAppearance.Light));
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
