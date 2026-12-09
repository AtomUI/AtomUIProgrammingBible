using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls;
using AtomUI.Localization;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Workbench.Extensions.Controls;
using Workbench.Extensions.Controls.Themes.Harbor;
using Workbench.Extensions.DesignLanguages.Harbor;
using Workbench.Extensions.Resources;

namespace Workbench.LanguageConsumer;

public sealed partial class App : Application
{
    public static ThemeSelection BaseTheme { get; } =
        ThemeSelection.Of<AntDesignLanguage>().WithoutTheme().WithAppearance(ThemeAppearance.Light);

    public static ThemeSelection HarborDefault { get; } =
        ThemeSelection.Of<HarborLanguage>().WithoutTheme().WithAppearance(ThemeAppearance.Light);

    public static ThemeSelection CedarCompact { get; } =
        HarborDefault.WithTheme(HarborWorkbenchExtensions.CedarTheme).WithDensity(DesignDensity.Compact);

    public static void ConfigureAtomUI(IAtomUIBuilder builder)
    {
        builder.UseDesktopControls();
        builder.UseWorkbenchControls();
        builder.UseAntDesign();
        builder.UseHarbor(static language => language.AddHarborWorkbench());
        builder.WithInitialTheme(BaseTheme);
        builder.UseWorkbenchResources();
        builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN]);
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
