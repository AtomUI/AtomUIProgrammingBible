using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Generated.WorkbenchExtensionsDesignLanguagesHarbor;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;
using Avalonia.Media;

namespace Workbench.Extensions.DesignLanguages.Harbor;

[LanguageDesignToken]
public partial class HarborToken : AntDesignToken
{
    /// <summary>Gap between a task description and its primary action, in DIPs.</summary>
    public partial double ActionGap { get; set; }
}

[DesignLanguage]
public sealed class HarborLanguage : DesignLanguage<HarborToken>
{
    private static readonly AntDesignLanguage AntDesign = new();

    public override string Id => "Harbor";

    public override DesignLanguageAxes Axes { get; } = new(
        [AntDesignLanguage.DefaultStyle], AntDesignLanguage.DefaultStyle,
        [DesignDensity.Default, DesignDensity.Compact], [DesignIdiom.Desktop],
        [GlobalTokenSchema.Get(nameof(DesignToken.ColorPrimary))]);

    public override void DefineSeeds(in DesignVariant variant, DesignToken seed, HarborToken languageSeed)
    {
        AntDesign.DefineSeeds(variant, seed, languageSeed);
        seed.ColorPrimary = Color.Parse("#3156C8");
    }

    public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, HarborToken language)
    {
        AntDesign.DeriveLanguage(variant, seed, language);
        language.ActionGap = variant.Density == DesignDensity.Compact ? 14 : 20;
    }

    public override void DeriveGlobal(in TokenEvaluationContext<HarborToken> context, DesignToken token) =>
        AntDesign.DeriveGlobal(new TokenEvaluationContext<AntDesignToken>(context.Variant, context.Language), token);
}

public static class HarborLanguageExtensions
{
    /// <summary>Enables the Harbor language and configures its value packages.</summary>
    public static IAtomUIBuilder UseHarbor(this IAtomUIBuilder builder,
        Action<DesignLanguageBuilder<HarborLanguage>> configure)
    {
        DesignLanguageRegistration.Register(builder.Theme);
        configure(new DesignLanguageBuilder<HarborLanguage>(builder));
        return builder;
    }
}
