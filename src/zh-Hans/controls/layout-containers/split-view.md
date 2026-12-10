---
title: 侧栏
---

## 8.7 侧栏

在桌面订单页面中，使用 `AtomUI.Desktop.Controls.SplitView` 把导航栏与正文放在同一个视图内。`Pane` 提供侧栏，默认内容槽提供正文。AtomUI 6.3.3 的该类型标记为不支持 Browser，本节使用桌面 `AtomUI.Desktop.Controls.Window`。 [SplitView 源码](https://github.com/AtomUI/AtomUI/blob/v6.3.3/src/AtomUI.Desktop.Controls/SplitView/SplitView.cs)

```xml
<atom:SplitView x:Name="Sidebar" DisplayMode="Inline" OpenPaneLength="176"
                CompactPaneLength="52" PanePlacement="Left">
    <atom:SplitView.Pane>
        <TextBlock Margin="14" Text="订单导航" />
    </atom:SplitView.Pane>
    <TextBlock Margin="18" Text="待发货订单" />
</atom:SplitView>
```

| `DisplayMode` | 关闭时 | 打开时 |
| --- | --- | --- |
| `Inline` | 正文使用完整宽度 | 为侧栏留出 `OpenPaneLength` |
| `Overlay` | 正文使用完整宽度 | 侧栏覆盖正文边缘 |
| `CompactInline` | 为窄侧栏保留 `CompactPaneLength` | 增加留位直至完整侧栏宽度 |
| `CompactOverlay` | 保留窄侧栏宽度 | 窄栏之外的部分覆盖正文 |

将切换按钮放在覆盖区域之外，并用 `IsPaneOpen` 切换开关。`PanePlacement` 用于指定左右位置。AtomUI 在 Avalonia 侧栏基础上提供开合动效属性，布局模式决定正文是否让位。

在手册仓库根目录运行以下命令。打开侧栏并保持打开，再切换到 Overlay。比较同一个正文区的宽度，以及侧栏是否覆盖订单左侧内容。 [桌面示例说明](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/LayoutSidebar)

```sh
dotnet run --project samples/LayoutSidebar/LayoutSidebar.csproj -c Release
```

![Inline 模式下侧栏打开，订单正文为它让出位置](./images/split-view-open.webp)
