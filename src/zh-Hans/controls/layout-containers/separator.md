---
title: 分隔线
---

## 8.4 分隔线

在订单详情中用 `AtomUI.Desktop.Controls.Separator` 分隔段落。要在同一行分隔两个操作，用默认竖直的 `VerticalSeparator`。普通水平分隔可省略标题，有标题时再设置位置。

带标题的分隔线由标题两侧的 `SeparatorRail` 分段绘制。移动标题时，两段长度会重新分配。只想调整标题位置时，从分隔线本身设置，避免给模板内的线段固定宽度。

```xml
<atom:Separator />
<atom:Separator Title="配送" TitlePosition="Center" />
<StackPanel Orientation="Horizontal" Spacing="8">
    <TextBlock VerticalAlignment="Center" Text="标准" />
    <atom:VerticalSeparator Height="18" />
    <TextBlock VerticalAlignment="Center" Text="加急" />
</StackPanel>
```

`Orientation` 决定线条方向，`Title` 和 `TitlePosition` 用于水平分隔，标题位置默认居中。竖线应有可用高度，可以让父布局提供，也可以像上例一样显式给出。`TopInset`、`BottomInset` 分别设置竖线的上、下留白。水平线的标题靠边时，用 `TitleEdgeDistance` 调整距离，`IsTitleEdgeLineVisible` 控制外侧短线。主题在未设置相应本地值时提供有效间距。 [分隔线属性源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Separator/AbstractSeparator.cs) · [桌面分隔线源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Separator/Separator.cs)

给内容四周画边界时，可用 `DashedBorder` 的 `StrokeDashArray` 声明虚线，或用 `PixelAlignedBorder` 处理边框对齐。本例在 Browser 中展示基本边框外观。实际桌面缩放下的细线表现需要按目标宿主和缩放值核对。

点击 Move title，比较同一标题在中间和左侧的位置。竖线的位置保持不变。

![无标题和带标题的水平分隔线，行内竖线及两种边框](./images/separator-orientations.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Separator_Basic" height="414" source="true" />
