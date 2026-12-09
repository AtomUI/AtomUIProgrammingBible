using AtomUI.Theme.DesignTokens;

namespace Workbench.Extensions.Controls;

/// <summary>Design tokens of <see cref="DraftSaveBar"/>.</summary>
[ControlDesignToken]
public sealed partial class DraftSaveBarToken : AbstractControlDesignToken
{
    /// <summary>Horizontal space, in DIPs, between the draft caption and its action.</summary>
    public partial double ActionSpacing { get; set; }
}
