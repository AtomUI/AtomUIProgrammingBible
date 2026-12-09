using AtomUI.Controls;
using AtomUI.Media;
using Avalonia;
using Avalonia.Media;

namespace Workbench.Extensions.Resources;

/// <summary>A 24-unit document glyph for the draft header.</summary>
public sealed class DraftMark : Icon
{
    private static readonly DrawingInstruction[] Shapes =
    [
        new PathDrawingInstruction
        {
            Data = StreamGeometry.Parse("M5,2 H14 L20,8 V22 H5 Z M7,4 V20 H18 V9 H13 V4 Z M15,5 V7 H17 Z"),
            FillBrush = IconBrushType.Fill
        }
    ];

    public DraftMark()
    {
        IconTheme = IconThemeType.Filled;
        ViewBox = new Rect(0, 0, 24, 24);
    }

    public override Icon CreateInstance() => new DraftMark();

    protected override IList<DrawingInstruction> DrawingInstructions => Shapes;
}
