---
title: 滚动区域
---

## 8.8 滚动区域

用 `AtomUI.Desktop.Controls.ScrollViewer` 将溢出内容放入固定视口，滚动条 `ScrollBar` 由容器模板连接到相应轴。嵌套场景中，分别读取内外两层的 `Extent`、`Viewport` 和 `Offset`，即可判断这一格滚轮移动了哪层。

`ScrollBarThumb` 是滚动条中随偏移移动的把手。拖动内层把手时，观察内层偏移变化及外层位置。把手的移动距离与内容滚动距离采用不同的比例，保存阅读位置时使用滚动容器的 `Offset`。

```xml
<atom:ScrollViewer x:Name="Outer" Height="270" VerticalScrollBarVisibility="Visible"
                   IsLiteMode="False">
    <StackPanel Spacing="12" Margin="0,0,12,0">
        <TextBlock Text="外层开始" />
        <atom:ScrollViewer x:Name="Inner" Height="180" VerticalScrollBarVisibility="Visible"
                           IsLiteMode="False" IsScrollChainingEnabled="True">
            <StackPanel x:Name="Rows" />
        </atom:ScrollViewer>
        <Border Height="260"><TextBlock Text="外层剩余内容" /></Border>
    </StackPanel>
</atom:ScrollViewer>
```

给 `Rows` 放入 20 个高度为 34 DIP 的项目。内层内容高度 680 DIP，视口 180 DIP，纵向最大偏移为 500 DIP。两层都设为 `Visible` 可以观察滚动条位置。`AllowAutoHide` 控制自动隐藏。定制轨道和滑块时，分别在局部 `ScrollBar` 和 `Thumb` 主题中检查 `PART_Track`、`PART_Thumb`。`IsLiteMode` 为真时，内容可延伸到滚动条下方，滚动条的可见交互区域随主题状态变化。正文示例关闭轻量模式，使两条滚动条容易区分。 [ScrollViewer 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/ScrollViewer/ScrollViewer.cs) · [视口与偏移](../../fundamentals/layout-and-input.md)

1. 在内层列表滚到底，读取 Inner 500、Outer 0。
2. 将指针留在内层可见行，继续向下滚一格，读出 Outer 增大。
3. 将 Chaining on 切换为 Chaining off，再在内层末端滚动，核对外层偏移保持。
4. 用 Reset 把两层位置归零，拖动内层滚动条把手，核对 Inner 的读数与把手位置一起改变。

![内层到达 500 DIP，外层仍位于顶部](./images/nested-scroll-boundary.webp)

![继续滚动后，内层停在边界，外层偏移增加](./images/nested-scroll-chained.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="ScrollViewer_NestedScroll" height="410" source="true" />
