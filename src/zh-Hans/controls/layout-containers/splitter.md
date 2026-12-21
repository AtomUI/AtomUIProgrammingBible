---
title: 分割面板
---

## 8.6 分割面板

让用户拖动订单列表与详情之间的边界时，用 `AtomUI.Desktop.Controls.Splitter`。该控件的默认 `Orientation="Vertical"` 指分隔把手竖直，两个面板左右排列。`Horizontal` 则把面板排在上下。

分割条上的 `AtomUI.Controls.Primitives.Thumb` 通过 `DragStarted`、`DragDelta` 和 `DragCompleted` 报告一次拖动。把手还能移动而面板不再缩小时，先读两侧面板的最小尺寸，再判断拖动是否失效。

```xml
<atom:Splitter Orientation="Vertical" Height="160" HandleSize="12">
    <Border atom:Splitter.DefaultSize="220" atom:Splitter.MinSize="132"
            atom:Splitter.MaxSize="320" atom:Splitter.Collapsible="Always">
        <TextBlock Text="订单列表" />
    </Border>
    <Border atom:Splitter.MinSize="170">
        <TextBlock Text="订单详情" />
    </Border>
</atom:Splitter>
```

把尺寸附加属性设在面板直接子项上。`DefaultSize` 提供初始尺寸，`Size` 用于指定当前控制尺寸，`MinSize` 和 `MaxSize` 划定拖动边界。`IsResizable` 可禁止某面板参与拖动。`Collapsible` 配置折叠入口，`IsCollapsed` 可由应用读取或切换。拖到最小尺寸，再折叠和恢复，区分约束与折叠状态。若宽度应自动随容器改变，改看[自适应面板](./breakpoints.md)。 [Splitter 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Splitter/Splitter.cs)

从 220 DIP 起，拖动把手向左逼近 132 DIP。检查左侧停在约束内、右侧得到空出的空间。点击 Collapse list，再点击 Restore list，验证折叠和恢复。

![拖动前两块面板同时可见，左侧从默认宽度开始](./images/splitter-before.webp)

![拖动后左侧达到最小宽度，右侧扩展](./images/splitter-after.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Splitter_Resize" height="275" source="true" />
