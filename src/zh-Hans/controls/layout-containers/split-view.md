---
title: 侧栏
---

## 8.7 侧栏

侧栏要由用户随时打开，并能覆盖订单列表或让列表让出空间时，使用 `AtomUI.Desktop.Controls.SplitView`。若只想随宿主宽度自动缩短操作入口，请看[自适应面板](./breakpoints.md)。`Pane` 提供侧栏，默认内容槽提供正文。从 AtomUI 6.3.5 起，该控件可在 Browser 单视图中使用。 [6.4.0-preview.1 Browser 升级](../../extensions-and-deployment/migration-and-compatibility.md) · [SplitView 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/SplitView/SplitView.cs)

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

### 在线比较留位和覆盖

点击 **Toggle pane** 打开侧栏。在图示的 660 DIP 宽预览中，正文宽度由 612 DIP 减到 436 DIP，减少的 176 DIP 正好等于 `OpenPaneLength`。保持侧栏打开，点击 **Switch mode**，正文恢复到 612 DIP，左边一部分被侧栏覆盖。再点 **Toggle pane**，检查正文宽度保持不变。

![Inline 模式下侧栏打开，订单正文为它让出位置](./images/split-view-open.webp)

<case-preview version="release/6.0" library="AtomUIManualExamples" key="SplitView_Toggle" height="296" source="true" />

### 桌面练习

在手册仓库根目录运行以下命令。打开侧栏并保持打开，再切换到 Overlay。比较同一个正文区的宽度，以及侧栏是否覆盖订单左侧内容。 [桌面示例说明](https://github.com/AtomUI/AtomUIProgrammingBible/tree/release/6.0/samples/LayoutSidebar)

```sh
dotnet run --project samples/LayoutSidebar/LayoutSidebar.csproj -c Release
```
