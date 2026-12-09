using AtomUI;
using AtomUI.Generated.WorkbenchExtensionsResources;
using AtomUI.Localization;

namespace Workbench.Extensions.Resources;

[LanguageCatalog]
public enum WorkbenchLangResourceKind
{
    DraftTitle,
    Save
}

public static class WorkbenchResourcesExtensions
{
    /// <summary>Registers the workbench source-language catalog.</summary>
    public static IAtomUIBuilder UseWorkbenchResources(this IAtomUIBuilder builder)
    {
        GeneratedLanguageModuleRegistration.Register(builder.Localization);
        return builder;
    }
}
