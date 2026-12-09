using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(AntDesignLanguage))]

namespace Workbench.Extensions.Controls.Themes.AntDesign;

[ControlTokenRule]
internal sealed class DraftSaveBarTokenRule : IControlTokenRule<AntDesignToken, DraftSaveBarToken>
{
    public void Apply(in TokenEvaluationContext<AntDesignToken> context,
                      ControlTokenTarget<DraftSaveBarToken> target)
    {
        target.Own.ActionSpacing = target.Global.UniformlyPaddingXS + target.Global.UniformlyPaddingXXS;
    }
}
