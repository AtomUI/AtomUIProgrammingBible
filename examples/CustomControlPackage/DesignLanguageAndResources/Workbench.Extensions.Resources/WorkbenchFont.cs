using AtomUI.Fonts.Shared;
using Avalonia;
using Avalonia.Media.Fonts;

namespace Workbench.Extensions.Resources;

public static class WorkbenchFont
{
    private static readonly Uri CollectionKey = new("fonts:WorkbenchInter");

    public const string Family = "fonts:WorkbenchInter#Inter";

    /// <summary>Registers the embedded Inter Regular face.</summary>
    public static AppBuilder WithWorkbenchFont(this AppBuilder builder) =>
        builder.ConfigureFonts(manager => FontCollectionRegistration.EnsureRegistered(
            manager, CollectionKey, static () => new Collection()));

    private sealed class Collection() : EmbeddedFontCollection(CollectionKey,
        new Uri("avares://Workbench.Extensions.Resources/Assets"));
}
