using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Generated.WorkbenchExtensionsControlsThemesAntDesign;
using AtomUI.Theme.Languages;

namespace Workbench.Extensions.Controls.Themes.AntDesign;

public static class AntDesignWorkbenchExtensions
{
    /// <summary>Registers Workbench token values for the active Ant Design language.</summary>
    public static DesignLanguageBuilder<AntDesignLanguage> AddWorkbenchControls(
        this DesignLanguageBuilder<AntDesignLanguage> language)
    {
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
