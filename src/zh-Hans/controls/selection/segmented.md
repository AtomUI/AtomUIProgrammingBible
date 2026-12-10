---
title: 分段选择
---

## 12.4 分段选择

`Segmented` 适合让读者在少量固定视图中快速选择。用 `SelectedIndex` 或 `SelectedItem` 读取当前分段，通过绑定或监听 `SelectionChanged` 更新内容区域。

```xml
<atom:Segmented x:Name="Views" SelectedIndex="0">
    <atom:SegmentedItem Content="Overview" />
    <atom:SegmentedItem Content="Exceptions" />
    <atom:SegmentedItem Content="Archive" IsEnabled="False" />
</atom:Segmented>
```

内容区域由应用渲染。顺序固定时可以按索引选择显示内容。动态构造分段时，用对应的数据对象决定显示哪一页。界面需要自己承载多个页面内容时，可用带内容宿主的标签页。 [Segmented 实现](https://github.com/AtomUI/AtomUI/blob/v6.3.4/src/AtomUI.Controls/Segmented/AbstractSegmented.cs) · [标签页与标签栏](../navigation/tabs.md)

点击 Exceptions，核对内容区显示两单待打包复核。点击禁用的 Archive 后仍保留 Exceptions。点击 Show overview 验证程序更新选择时，分段和内容一起回到 Overview。

![选中 Exceptions，正文显示两单需要打包复核，Archive 保持禁用](./images/segmented-view-selection.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Segmented_Switch" height="280" source="true" />
