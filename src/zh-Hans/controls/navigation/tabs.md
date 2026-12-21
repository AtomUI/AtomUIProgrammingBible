---
title: 标签页与标签栏
---

## 10.5 标签页与标签栏

订单界面要同时管理页面内容时，选用桌面包的 `TabControl` 或卡片版 `CardTabControl`。内容由应用自己的宿主切换时，选用 `TabStrip` 或 `CardTabStrip`。这两个系列各有对应的项类型。

| 控件 | 项类型 | 内容交给谁 |
| --- | --- | --- |
| `TabControl`、`CardTabControl` | `TabItem`，用 `Header` 和 `Content` 描述一页 | 控件显示选中的页面 |
| `TabStrip`、`CardTabStrip` | `TabStripItem`，用 `Content` 描述条带上的标签 | 应用读取选择后更新自己的内容区 |

```xml
<atom:CardTabControl x:Name="Cards" IsShowAddTabButton="True"
                     IsTabClosable="True" AddTabRequest="AddCardTab">
    <atom:TabItem Header="Orders" Content="Hosted page: Orders" />
    <atom:TabItem Header="Shipping" Content="Hosted page: Shipping" />
</atom:CardTabControl>
```

应用在 `AddTabRequest` 中添加标签，必要时将 `SelectedItem` 指向新项。点击关闭按钮会走 `CloseTab`，可在 `Closing` 中处理未保存内容并取消；成功后可在 `Closed` 中核对实际接替项。窄宽度下可以通过所用主题提供的溢出入口选回标签，应用仍可从 `SelectedItem` 读到真实选中项。 [BaseTabControl 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/TabControl/BaseTabControl.cs) · [CardTabControl 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/TabControl/CardTabControl.cs)

```xml
<atom:TabStrip x:Name="Filters" SelectionChanged="OnStripSelectionChanged">
    <atom:TabStripItem Content="Open" />
    <atom:TabStripItem Content="Closed" />
</atom:TabStrip>
```

同样可以换为卡片条带，由 `SelectionChanged` 更新外部内容。示例在同一页面保留无卡片和卡片两组，并让两个条带的选择共同决定 App content 的读数。 [BaseTabStrip 源码](https://github.com/AtomUI/AtomUI/blob/v6.4.0-preview.1/src/AtomUI.Desktop.Controls/TabControl/TabStrip/BaseTabStrip.cs)

点击 Narrow card tabs，于窄态打开溢出菜单并选择 Archive。使用加号添加草稿，再关闭当前卡片页，观察 Hosted page 和 Selected card 是否同时更新。点击下方 Open、Closed 或 Local、Remote，会更新 App content。

![窄卡片标签栏打开溢出菜单，保留独立的当前内容读数](./images/tab-overflow.webp)

![内容标签页显示所选页面，下方条带由应用更新独立内容区](./images/tab-strip-and-host.webp)

数据绑定的 `TabControl` 与 `CardTabControl` 用 `ItemTemplate` 生成页签标题，`ContentTemplate` 生成页面内容。要把标题组居中时设置 `TabStripAlignment`，尺寸在宿主上设置 `SizeType`。若父页面会缓存内容，让父页面和页签共享同一个视图模型，来回切换两次，检查标题、内容与当前项始终对应。

<case-preview version="release/6.0" library="AtomUIManualExamples" key="Tabs_Selection" height="520" source="true" />
