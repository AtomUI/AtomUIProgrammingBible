using AtomUI.Theme;
using Button = AtomUI.Desktop.Controls.Button;

namespace Workbench.Extensions.Controls;

// A single action button is present in each supported template.
[SemanticPart(
    "action",
    SelectorClass = "semantic-action",
    ContractType = typeof(Button),
    Cardinality = SemanticPartCardinality.Single,
    Since = "1.0.0")]
public sealed partial class DraftSaveBar
{
}
