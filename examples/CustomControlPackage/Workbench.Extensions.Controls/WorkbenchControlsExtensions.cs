using AtomUI;

namespace Workbench.Extensions.Controls;

public static class WorkbenchControlsExtensions
{
    /// <summary>Enables the Workbench control package.</summary>
    public static IAtomUIBuilder UseWorkbenchControls(this IAtomUIBuilder builder) =>
        AtomUI.Generated.WorkbenchExtensionsControls.PackageMetadata.Definition.Register(builder);
}
