---
title: 间距与紧凑组合
---

## 8.3 间距与紧凑组合

用 `AtomUI.Desktop.Controls.Space` 给相邻操作留间距，用 `CompactSpace` 将同一字段组的输入框做成连续边缘。示例上半部分有三个独立操作，下半部分用前缀和两个输入框拼出订单引用。

排查宽度时还要看外层布局。`AdaptiveSpacingDockPanel` 会为可见的停靠项预留间距。隐藏侧边项后，先看剩余宽度是否变大，再检查紧凑组内星号列的分配。

```xml
<atom:Space Orientation="Horizontal" ItemSpacing="8" LineSpacing="8">
    <atom:Button Content="预览" />
    <atom:Button Content="保存草稿" />
    <atom:Button Content="提交" />
</atom:Space>

<atom:CompactSpace Orientation="Horizontal" Width="320">
    <atom:CompactSpaceAddOn Content="ORD-" />
    <atom:LineEdit Text="1001" atom:CompactSpace.ItemSize="1*" />
    <atom:LineEdit Text="CN" atom:CompactSpace.ItemSize="80" />
</atom:CompactSpace>
```

`Space.Orientation` 决定排列方向。`ItemSpacing` 用于项间间距，`LineSpacing` 用于行间间距。需要在相邻项之间放分隔线时可设置 `SplitTemplate`。`CompactSpace.ItemSize` 使用 Avalonia 的 `GridLength`，默认按内容度量（`Auto`），可指定固定尺寸或星号份额。需要给组尾保留剩余空间时，可放一个 `CompactSpaceFiller`，位置必须在最后。样式支持紧凑组合的控件会根据自己在组里的位置处理边角和相邻边框。 [Space 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Space/Space.cs) · [CompactSpace 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/Space/CompactSpace.cs)

点击 Increase spacing，在 8 和 24 DIP 间切换。点击 Toggle vertical 改变排列方向。再把焦点从一个输入框移到另一个，观察连接处的边框。

![独立操作之间留有间距，订单前缀和输入框相连](./images/space-and-compact.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Space_Compact" height="360" source="true" />
