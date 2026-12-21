---
title: 分段选择
---

## 12.4 分段选择

在同一区域切换少量固定视图时，用 `Segmented`。以 `SelectedItem` 表示当前条件，或在顺序固定时读取 `SelectedIndex`。`SelectionChanged` 之后再更新内容区。自定义选中滑块时，背景用 `IndicatorBackground`，边线用 `IndicatorBorderBrush` 和 `IndicatorBorderThickness`，圆角用 `IndicatorCornerRadius`。需要调整阴影时用 `IndicatorBoxShadows`。清除本地值即可恢复主题。

`SegmentedThumb` 绘制滑动的选中标记。连续切换两项时，业务视图跟随选中项更新，无需等待标记移动结束。

```xml
<atom:Segmented x:Name="Views" SelectedIndex="0">
    <atom:SegmentedItem Content="Overview" />
    <atom:SegmentedItem Content="Exceptions" />
    <atom:SegmentedItem Content="Archive" IsEnabled="False" />
</atom:Segmented>
```

内容区域由应用渲染。顺序固定时可以按索引选择显示内容。动态构造分段时，用对应的数据对象决定显示哪一页。界面需要自己承载多个页面内容时，可用带内容宿主的标签页。 [Segmented 实现](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Controls/Segmented/AbstractSegmented.cs) · [标签页与标签栏](../navigation/tabs.md)

点击 Exceptions，核对内容区显示两单待打包复核。点击禁用的 Archive 后仍保留 Exceptions。点击 Show overview 验证程序更新选择时，分段和内容一起回到 Overview。

![选中 Exceptions，正文显示两单需要打包复核，Archive 保持禁用](./images/segmented-view-selection.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Segmented_Switch" height="280" source="true" />
