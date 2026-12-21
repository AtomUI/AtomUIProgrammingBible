---
title: 瀑布流
---

## 8.5 瀑布流

六张订单卡片高度各异，缩小区域后，一部分卡片会换列。`AtomUI.Desktop.Controls.Masonry` 按可用宽度确定列数。在 `LayoutChanged` 里读最新布局快照。连续多次布局可能合成一次通知，同列内的移动也可能触发通知，所以不要用事件次数推算卡片移动了几次。

```xml
<atom:Masonry MinColumnWidth="148" MaxColumnCount="3" ColumnGap="12" RowGap="12">
    <Border Height="86"><TextBlock Text="A · 标签" /></Border>
    <Border Height="142"><TextBlock Text="B · 纸箱" /></Border>
    <Border Height="112"><TextBlock Text="C · 胶带" /></Border>
</atom:Masonry>
```

| 成员 | 用途 |
| --- | --- |
| `ColumnCount` | 需要固定列数时显式指定。 |
| `MinColumnWidth`、`MaxColumnCount` | 自动列数的宽度和数量约束。该版本的注册默认值为 320 DIP 和 4。 |
| `ColumnInfo` | 用响应式值按断点选择列数，例如 `"xs: 1, sm: 2, md: 3"`。 |
| `ColumnGap`、`RowGap` | 列间和同一列内的项间距离，默认均为 16 DIP。 |
| `LayoutStrategy` | 默认 `StableColumns`，优先保留已有项的列归属。可按场景选择按最短列重排的策略。 |

固定内容可以像示例一样直接声明控件。列表数据更适合通过 `ItemsSource` 与 `ItemTemplate` 提供。点击 Wide 时，示例的 560 DIP 可容纳三列。点击 Narrow 变为 330 DIP，可容纳两列。用卡片编号核对每条记录仍出现一次。 [Masonry 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Masonry/Masonry.cs)

![六张不同高度的卡片占据三列，并显示当前可用宽度](./images/masonry-columns.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Masonry_Resize" height="490" source="true" />
