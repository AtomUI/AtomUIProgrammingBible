using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Generated.WorkbenchExtensionsControlsThemesHarbor;
using AtomUI.Theme.Languages;
using Workbench.Extensions.Controls.Themes.AntDesign;
using Workbench.Extensions.DesignLanguages.Harbor;

[assembly: DesignLanguageThemePackage(typeof(HarborLanguage))]

namespace Workbench.Extensions.Controls.Themes.Harbor;

[ControlTokenRule]
internal sealed class HarborDraftSaveBarRule : IControlTokenRule<HarborToken, DraftSaveBarToken>
{
    public void Apply(in TokenEvaluationContext<HarborToken> context, ControlTokenTarget<DraftSaveBarToken> target)
    {
        target.Own.ActionSpacing = context.Language.ActionGap;
    }
}

public static class HarborWorkbenchExtensions
{
    public const string CedarTheme = "HarborCedar";

    /// <summary>Registers inherited values, the Harbor rule, and Cedar's compiled theme.</summary>
    public static DesignLanguageBuilder<HarborLanguage> AddHarborWorkbench(
        this DesignLanguageBuilder<HarborLanguage> language)
    {
        var ant = new DesignLanguageBuilder<AntDesignLanguage>(language.Root);
        ant.AddDesktopControls().AddWorkbenchControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        ThemePackageRegistration.Register(language.Theme);
        return language;
    }
}
