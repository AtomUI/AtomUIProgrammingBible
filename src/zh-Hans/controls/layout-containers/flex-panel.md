---
title: 弹性布局
---

## 8.2 弹性布局

一组订单操作需要尽量排成一行、空间不足时自动换行，可以用 `AtomUI.Controls.FlexPanel`。把 `Wrap` 设为 `Wrap`，再给子项基础尺寸和伸缩权重。宽时观察行内的余量分配，窄时观察分行。

```xml
<atom:FlexPanel Direction="Row" Wrap="Wrap" ColumnSpacing="8" RowSpacing="8">
    <Border Flex.Basis="144" Flex.Grow="1"><TextBlock Text="订单" /></Border>
    <Border Flex.Basis="144" Flex.Grow="1"><TextBlock Text="仓库" /></Border>
    <Border Flex.Basis="144" Flex.Grow="2"><TextBlock Text="配送" /></Border>
</atom:FlexPanel>
```

| 成员 | 决定什么 |
| --- | --- |
| `Direction` | 主轴方向，默认 `Row`。`Column` 把主轴改为纵向。 |
| `Wrap` | 默认为不换行。开启后根据基础尺寸、间隔和可用空间分行。 |
| `Flex.Basis`、`Flex.Grow`、`Flex.Shrink` | 子项在主轴上的基础尺寸、分配剩余空间时的权重，以及空间不足时的收缩权重。Grow 分配的是余量。 |
| `JustifyContent`、`AlignItems`、`AlignContent` | 分别控制行内主轴对齐、同一行的交叉轴对齐、多行整体的交叉轴布局。 |

宽度改变后，先核对行数，再核对各行内的宽度。`Grow` 在所属行内分配空间，因此换行后单独一项可以占满下一行。在横向没有上限的容器里，应先给 FlexPanel 有限宽度。 [FlexPanel 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/FlexPanel/FlexPanel.cs)

![三个弹性项目在宽容器内排成一行，第三项分到更多剩余空间](./images/flex-wrap-wide.webp)

![窄容器中前两项在第一行，第三项换行](./images/flex-wrap-narrow.webp)

把三个 144 DIP 的基础宽度和两个 8 DIP 的间距相加，至少需要 448 DIP 才能保持一行。选择 Compact 时可用 504 DIP，仍为一行。选择 Narrow 时只剩 400 DIP，最后一项换到第二行。 [响应式断点与在线示例](./breakpoints.md)
